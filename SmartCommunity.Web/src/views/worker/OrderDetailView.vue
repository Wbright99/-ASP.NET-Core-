<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { showToast, showConfirmDialog, showLoadingToast } from 'vant'
import { getOrderById, checkInOrder, checkOutOrder, completeOrder, acceptOrder } from '@/api'

const route = useRoute()
const router = useRouter()
const order = ref<any>(null)
const completeRemark = ref('')
const loading = ref(false)

const statusMap: Record<number, { text: string; color: string; icon: string }> = {
  0: { text: '待派单', color: '#ff976a', icon: 'clock-o' },
  1: { text: '待接单', color: '#1989fa', icon: 'logistics' },
  2: { text: '已接单', color: '#07c160', icon: 'checked' },
  3: { text: '服务中', color: '#7232dd', icon: 'play-circle-o' },
  4: { text: '已完成', color: '#52c41a', icon: 'success' },
  5: { text: '已取消', color: '#c8c9cc', icon: 'close' },
}

const statusSteps = [
  { status: 1, label: '已派单' },
  { status: 2, label: '已接单' },
  { status: 3, label: '服务中' },
  { status: 4, label: '已完成' },
]

onMounted(loadOrder)

async function loadOrder() {
  loading.value = true
  try {
    const res = await getOrderById(Number(route.params.id))
    order.value = res.data
  } catch {
    showToast('加载失败')
  } finally { loading.value = false }
}

const onAcceptOrder = async () => {
  await showConfirmDialog({ title: '确认接单？' })
  const toast = showLoadingToast('处理中...')
  try {
    await acceptOrder(order.value.id)
    toast.close()
    showToast('接单成功')
    loadOrder()
  } catch { toast.close() }
}

const onCheckIn = async () => {
  await showConfirmDialog({ title: '确认签到？', message: '签到后将开始服务计时' })
  const toast = showLoadingToast('签到中...')
  try {
    await checkInOrder(order.value.id)
    toast.close()
    showToast('签到成功')
    loadOrder()
  } catch { toast.close() }
}

const onCheckOut = async () => {
  await showConfirmDialog({ title: '确认签出？', message: '签出后请完成服务记录' })
  const toast = showLoadingToast('签出中...')
  try {
    await checkOutOrder(order.value.id)
    toast.close()
    showToast('签出成功')
    loadOrder()
  } catch { toast.close() }
}

const onComplete = async () => {
  const toast = showLoadingToast('提交中...')
  try {
    await completeOrder(order.value.id, { serviceRecord: completeRemark.value })
    toast.close()
    showToast({ type: 'success', message: '服务已完成' })
    router.back()
  } catch { toast.close() }
}
</script>

<template>
  <div class="detail-page" v-if="order">
    <!-- 订单状态头部 -->
    <div class="detail-header" :class="`status-${order.status}`">
      <van-icon :name="statusMap[order.status]?.icon || 'clock-o'" size="32" color="#fff" />
      <div>
        <h2>{{ statusMap[order.status]?.text }}</h2>
        <p>{{ order.orderNo }}</p>
      </div>
    </div>

    <!-- 状态时间线 -->
    <div class="page-card" v-if="order.status <= 4">
      <h3 class="section-title">订单进度</h3>
      <div class="timeline">
        <div class="timeline-item" v-for="step in statusSteps" :key="step.status"
          :class="{ active: order.status >= step.status, current: order.status === step.status }">
          <div class="timeline-dot">
            <van-icon v-if="order.status > step.status" name="success" size="14" />
          </div>
          <div class="timeline-content">
            <span class="timeline-label">{{ step.label }}</span>
          </div>
        </div>
      </div>
    </div>

    <div class="page-card">
      <h3 class="section-title">订单信息</h3>
      <van-cell-group inset>
        <van-cell title="服务项目" :value="order.serviceItemName" icon="gem-o" />
        <van-cell title="客户姓名" :value="order.userName" icon="contact" />
        <van-cell v-if="order.userPhone" title="联系电话" :value="order.userPhone" icon="phone-o" />
        <van-cell title="服务地址" :value="order.serviceAddress || '未填写'" icon="location-o" />
        <van-cell title="预约时间" :value="order.serviceTime ? new Date(order.serviceTime).toLocaleString() : '待定'" icon="clock-o" />
        <van-cell title="订单金额" :value="'¥' + order.amount" icon="gold-coin-o" />
        <van-cell title="备注" :value="order.remark || '无'" icon="comment-o" />
      </van-cell-group>
    </div>

    <div class="page-card">
      <h3 class="section-title">服务记录</h3>
      <van-cell-group inset>
        <van-cell title="签到时间" :value="order.checkInTime ? new Date(order.checkInTime).toLocaleString() : '未签到'" icon="sign" />
        <van-cell title="签出时间" :value="order.checkOutTime ? new Date(order.checkOutTime).toLocaleString() : '未签出'" icon="sign" />
        <van-cell v-if="order.serviceRecord" title="服务记录" :value="order.serviceRecord" icon="notes-o" />
      </van-cell-group>
    </div>

    <!-- 操作按钮 -->
    <div class="action-area">
      <van-button v-if="order.status === 1" type="primary" block round size="large" @click="onAcceptOrder">
        <van-icon name="checked" /> 接单
      </van-button>
      <van-button v-if="order.status === 2" type="primary" block round size="large" @click="onCheckIn">
        <van-icon name="sign" /> 签到开始服务
      </van-button>
      <van-button v-if="order.status === 3 && !order.checkOutTime" type="warning" block round size="large" @click="onCheckOut">
        <van-icon name="sign" /> 签出结束服务
      </van-button>
      <template v-if="order.status === 3 && order.checkOutTime">
        <div class="page-card" style="margin-bottom:12px">
          <h3 class="section-title">服务记录</h3>
          <van-field v-model="completeRemark" type="textarea" placeholder="请填写本次服务记录（选填）" rows="3" autosize />
        </div>
        <van-button type="success" block round size="large" @click="onComplete">
          <van-icon name="checked" /> 完成服务
        </van-button>
      </template>
    </div>
  </div>
</template>

<style scoped>
.detail-page { padding-bottom: 80px; }

.detail-header {
  padding: 28px 24px;
  border-radius: 0 0 20px 20px;
  color: #fff;
  display: flex;
  align-items: center;
  gap: 16px;
  margin-bottom: 16px;
}
.detail-header.status-0 { background: linear-gradient(135deg, #ff976a, #ffd21e); }
.detail-header.status-1 { background: linear-gradient(135deg, #1989fa, #07c160); }
.detail-header.status-2 { background: linear-gradient(135deg, #07c160, #1989fa); }
.detail-header.status-3 { background: linear-gradient(135deg, #7232dd, #1989fa); }
.detail-header.status-4 { background: linear-gradient(135deg, #52c41a, #07c160); }
.detail-header h2 { font-size: 22px; margin: 0 0 4px; }
.detail-header p { font-size: 14px; opacity: 0.85; margin: 0; font-family: monospace; }

.page-card {
  background: #fff;
  border-radius: 12px;
  padding: 20px;
  margin: 0 12px 12px;
  box-shadow: 0 2px 8px rgba(0,0,0,0.04);
}
.section-title { font-size: 16px; font-weight: 600; margin: 0 0 12px; color: #333; }

/* 时间线 */
.timeline { display: flex; flex-direction: column; gap: 0; }
.timeline-item {
  display: flex;
  align-items: center;
  gap: 12px;
  padding: 10px 0;
  position: relative;
}
.timeline-item:not(:last-child)::after {
  content: '';
  position: absolute;
  left: 11px;
  top: 32px;
  width: 2px;
  height: calc(100% - 16px);
  background: #e8e8e8;
}
.timeline-item.active:not(:last-child)::after { background: #07c160; }
.timeline-dot {
  width: 24px;
  height: 24px;
  border-radius: 50%;
  background: #e8e8e8;
  display: flex;
  align-items: center;
  justify-content: center;
  flex-shrink: 0;
  z-index: 1;
}
.timeline-item.active .timeline-dot { background: #07c160; color: #fff; }
.timeline-item.current .timeline-dot { background: #1890ff; color: #fff; transform: scale(1.15); }
.timeline-label { font-size: 14px; color: #999; }
.timeline-item.active .timeline-label { color: #333; font-weight: 500; }
.timeline-item.current .timeline-label { color: #1890ff; font-weight: 600; }

.action-area { padding: 16px; }
</style>
