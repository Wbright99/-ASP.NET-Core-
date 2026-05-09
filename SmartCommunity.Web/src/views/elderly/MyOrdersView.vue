<script setup lang="ts">
import { ref, onMounted, computed } from 'vue'
import { showToast, showConfirmDialog } from 'vant'
import { getMyOrders, cancelOrder, rateOrder, payOrder } from '@/api'

const orders = ref<any[]>([])
const loading = ref(false)
const activeTab = ref(0)

const statusMap: Record<number, { text: string; color: string; icon: string }> = {
  0: { text: '待派单', color: '#ff976a', icon: 'clock-o' },
  1: { text: '已派单', color: '#1989fa', icon: 'logistics' },
  2: { text: '已接单', color: '#07c160', icon: 'checked' },
  3: { text: '服务中', color: '#7232dd', icon: 'play-circle-o' },
  4: { text: '已完成', color: '#969799', icon: 'success' },
  5: { text: '已取消', color: '#c8c9cc', icon: 'close' },
  6: { text: '已评价', color: '#969799', icon: 'comment-o' },
}

// 状态时间线
const statusSteps = [
  { status: 0, label: '提交订单' },
  { status: 1, label: '已派单' },
  { status: 2, label: '已接单' },
  { status: 3, label: '服务中' },
  { status: 4, label: '已完成' },
]

onMounted(loadOrders)

async function loadOrders() {
  loading.value = true
  try {
    const res = await getMyOrders()
    orders.value = res.data || []
  } catch {
    showToast('加载订单失败')
  } finally {
    loading.value = false
  }
}

const pendingOrders = computed(() => orders.value.filter(o => o.status <= 3))
const completedOrders = computed(() => orders.value.filter(o => o.status >= 4))

const onCancel = async (id: number) => {
  await showConfirmDialog({ title: '确认取消此订单？' })
  try {
    await cancelOrder(id)
    showToast('已取消')
    loadOrders()
  } catch { /* handled by interceptor */ }
}

const onPay = async (id: number) => {
  try {
    await payOrder(id)
    showToast({ type: 'success', message: '支付成功' })
    loadOrders()
  } catch { /* handled by interceptor */ }
}

const showRate = ref(false)
const rateForm = ref({ orderId: 0, rating: 5, content: '' })
const onRate = (id: number) => {
  rateForm.value = { orderId: id, rating: 5, content: '' }
  showRate.value = true
}
const onSubmitRate = async () => {
  try {
    await rateOrder(rateForm.value.orderId, { rating: rateForm.value.rating, content: rateForm.value.content })
    showToast('评价成功')
    showRate.value = false
    loadOrders()
  } catch { /* handled by interceptor */ }
}

const getTimeForStatus = (order: any, status: number) => {
  if (status === 0) return order.createdAt ? new Date(order.createdAt).toLocaleString() : ''
  if (status === 2) return order.updatedAt ? new Date(order.updatedAt).toLocaleString() : ''
  if (status === 3) return order.checkInTime ? new Date(order.checkInTime).toLocaleString() : ''
  if (status === 4) return order.checkOutTime ? new Date(order.checkOutTime).toLocaleString() : ''
  return ''
}
</script>

<template>
  <div class="orders-page">
    <van-tabs v-model:active="activeTab" type="card" class="order-tabs">
      <van-tab :title="`进行中 (${pendingOrders.length})`">
        <van-pull-refresh v-model="loading" @refresh="loadOrders">
          <van-empty v-if="pendingOrders.length === 0 && !loading" description="暂无进行中的订单" />
          <div class="order-card" v-for="o in pendingOrders" :key="o.id">
            <div class="order-header">
              <span class="order-no">{{ o.orderNo }}</span>
              <van-tag :color="statusMap[o.status]?.color" plain size="medium">
                <van-icon :name="statusMap[o.status]?.icon" /> {{ statusMap[o.status]?.text }}
              </van-tag>
            </div>
            <div class="order-info">
              <h3>{{ o.serviceItemName }}</h3>
              <p><van-icon name="clock-o" size="14" /> {{ o.serviceTime ? new Date(o.serviceTime).toLocaleString() : '待定' }}</p>
              <p><van-icon name="location-o" size="14" /> {{ o.serviceAddress || '未填写' }}</p>
              <p v-if="o.workerName"><van-icon name="manager-o" size="14" /> 服务人员: {{ o.workerName }}</p>
            </div>

            <!-- 状态时间线 -->
            <div class="status-timeline" v-if="o.status < 5">
              <div class="timeline-step" v-for="step in statusSteps" :key="step.status"
                :class="{ active: o.status >= step.status, current: o.status === step.status }">
                <div class="step-dot"></div>
                <span class="step-label">{{ step.label }}</span>
              </div>
            </div>

            <div class="order-footer">
              <span class="order-amount">¥{{ o.amount }}</span>
              <div class="order-actions">
                <van-tag v-if="o.payStatus === 1" type="success" plain>已支付</van-tag>
                <van-tag v-else-if="o.status < 5" type="warning" plain>待支付</van-tag>
                <van-button v-if="o.status === 0" size="small" @click="onCancel(o.id)">取消</van-button>
                <van-button v-if="o.payStatus === 0 && o.status < 5" size="small" type="primary" @click="onPay(o.id)">自己支付</van-button>
              </div>
            </div>
          </div>
        </van-pull-refresh>
      </van-tab>

      <van-tab :title="`已完成 (${completedOrders.length})`">
        <van-pull-refresh v-model="loading" @refresh="loadOrders">
          <van-empty v-if="completedOrders.length === 0 && !loading" description="暂无已完成的订单" />
          <div class="order-card" v-for="o in completedOrders" :key="o.id">
            <div class="order-header">
              <span class="order-no">{{ o.orderNo }}</span>
              <van-tag :color="statusMap[o.status]?.color" plain size="medium">{{ statusMap[o.status]?.text }}</van-tag>
            </div>
            <div class="order-info">
              <h3>{{ o.serviceItemName }}</h3>
              <p>金额: <b style="color:#ee0a24">¥{{ o.amount }}</b></p>
              <p v-if="o.workerName">服务人员: {{ o.workerName }}</p>
              <p v-if="o.rating" class="rated">
                <van-rate :model-value="o.rating" :size="12" color="#ffd21e" void-icon="star" void-color="#eee" readonly />
                <span v-if="o.ratingContent" class="rate-content">{{ o.ratingContent }}</span>
              </p>
            </div>
            <div class="order-actions">
              <van-tag v-if="o.payStatus === 1" type="success" plain>已支付</van-tag>
              <van-tag v-else type="warning" plain>待支付</van-tag>
              <van-button v-if="o.status === 4" size="small" type="primary" @click="onRate(o.id)">评价</van-button>
              <van-button v-if="o.payStatus === 0" size="small" type="primary" @click="onPay(o.id)">自己支付</van-button>
            </div>
          </div>
        </van-pull-refresh>
      </van-tab>
    </van-tabs>

    <!-- 评价弹窗 -->
    <van-popup v-model:show="showRate" round position="bottom" :style="{ maxHeight: '80vh' }" safe-area-inset-bottom>
      <div class="rate-popup">
        <h3>服务评价</h3>
        <div class="rate-stars">
          <van-rate v-model="rateForm.rating" size="36" />
        </div>
        <van-field v-model="rateForm.content" type="textarea" placeholder="请对本次服务进行评价（选填）" rows="3" autosize />
        <van-button type="primary" block round size="large" @click="onSubmitRate" style="margin-top: 16px">提交评价</van-button>
      </div>
    </van-popup>
  </div>
</template>

<style scoped>
.orders-page { padding-bottom: 80px; }
.order-tabs { margin: 12px; }

.order-card {
  background: #fff;
  border-radius: 12px;
  padding: 18px 20px;
  margin: 12px;
  box-shadow: 0 2px 8px rgba(0,0,0,0.04);
  border: 1px solid #f0f0f0;
}
.order-header { display: flex; justify-content: space-between; align-items: center; margin-bottom: 10px; }
.order-no { font-size: 13px; color: #999; font-family: monospace; }
.order-info h3 { font-size: 17px; font-weight: 600; margin: 0 0 8px; color: #333; }
.order-info p { font-size: 13px; color: #666; margin: 0 0 6px; display: flex; align-items: center; gap: 6px; }
.order-info .rated { display: flex; align-items: center; gap: 8px; margin-top: 8px; }
.rate-content { font-size: 12px; color: #999; }

/* 状态时间线 */
.status-timeline {
  display: flex;
  align-items: flex-start;
  margin: 16px 0 12px;
  padding: 12px;
  background: #fafafa;
  border-radius: 8px;
  position: relative;
}
.timeline-step {
  flex: 1;
  display: flex;
  flex-direction: column;
  align-items: center;
  gap: 6px;
  position: relative;
}
.timeline-step::before {
  content: '';
  position: absolute;
  top: 6px;
  left: 50%;
  width: 100%;
  height: 2px;
  background: #e8e8e8;
}
.timeline-step:last-child::before { display: none; }
.timeline-step.active::before { background: #07c160; }
.step-dot {
  width: 14px;
  height: 14px;
  border-radius: 50%;
  background: #e8e8e8;
  border: 2px solid #fff;
  box-shadow: 0 0 0 1px #e8e8e8;
  z-index: 1;
}
.timeline-step.active .step-dot { background: #07c160; box-shadow: 0 0 0 1px #07c160; }
.timeline-step.current .step-dot { background: #1890ff; box-shadow: 0 0 0 1px #1890ff; transform: scale(1.2); }
.step-label { font-size: 11px; color: #999; }
.timeline-step.active .step-label { color: #07c160; }
.timeline-step.current .step-label { color: #1890ff; font-weight: 600; }

.order-footer {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-top: 12px;
  padding-top: 12px;
  border-top: 1px solid #f5f5f5;
}
.order-amount { font-size: 20px; font-weight: bold; color: #ee0a24; }
.order-actions { display: flex; gap: 8px; }

.rate-popup { padding: 24px 16px; }
.rate-popup h3 { text-align: center; margin: 0 0 16px; }
.rate-stars { text-align: center; margin-bottom: 16px; }
</style>
