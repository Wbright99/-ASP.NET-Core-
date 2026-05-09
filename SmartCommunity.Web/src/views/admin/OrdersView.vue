<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { showToast, showLoadingToast } from 'vant'
import { getOrdersPaged, assignOrder, getOrderById } from '@/api'
import request from '@/utils/request'

const orders = ref<any[]>([])
const workers = ref<any[]>([])
const loading = ref(false)
const activeStatus = ref(-1)

const statusOptions = [
  { text: '全部', value: -1 },
  { text: '待派单', value: 0 },
  { text: '已派单', value: 1 },
  { text: '已接单', value: 2 },
  { text: '服务中', value: 3 },
  { text: '已完成', value: 4 },
]

const statusMap: Record<number, { text: string; color: string }> = {
  0: { text: '待派单', color: '#fa8c16' },
  1: { text: '已派单', color: '#1890ff' },
  2: { text: '已接单', color: '#07c160' },
  3: { text: '服务中', color: '#722ed1' },
  4: { text: '已完成', color: '#52c41a' },
  5: { text: '已取消', color: '#999' },
}

onMounted(async () => {
  await Promise.all([loadOrders(), loadWorkers()])
})

async function loadOrders() {
  loading.value = true
  try {
    const params: any = { pageSize: 50 }
    if (activeStatus.value >= 0) params.status = activeStatus.value
    const res = await getOrdersPaged(params)
    orders.value = res.data?.items || []
  } catch { /* */ }
  finally { loading.value = false }
}

async function loadWorkers() {
  try {
    const res = await request.get('/user', { params: { role: 4, pageSize: 100 } })
    workers.value = res.data?.items || []
  } catch { /* */ }
}

// 派单
const showAssign = ref(false)
const assignOrderId = ref(0)
const selectedWorkerId = ref<number | null>(null)
const workerColumns = ref<any[]>([])

const onAssign = (id: number) => {
  assignOrderId.value = id
  selectedWorkerId.value = null
  workerColumns.value = workers.value.map(w => ({ text: `${w.realName} (${w.phone || w.username})`, value: w.id }))
  showAssign.value = true
}

const onWorkerConfirm = ({ selectedOptions }: any) => {
  selectedWorkerId.value = selectedOptions[0].value
  showAssign.value = false
  doAssign()
}

const doAssign = async () => {
  if (!selectedWorkerId.value) { showToast('请选择服务人员'); return }
  const toast = showLoadingToast('派单中...')
  try {
    await assignOrder(assignOrderId.value, { workerId: selectedWorkerId.value })
    toast.close()
    showToast({ type: 'success', message: '派单成功' })
    loadOrders()
  } catch { toast.close() }
}

// 订单详情
const showDetail = ref(false)
const detail = ref<any>(null)

const onViewDetail = async (id: number) => {
  try {
    const res = await getOrderById(id)
    detail.value = res.data
    showDetail.value = true
  } catch { showToast('加载失败') }
}
</script>

<template>
  <div class="orders-page">
    <div class="page-card">
      <div class="card-header">
        <h3>工单管理</h3>
        <p>管理和调度所有服务工单</p>
      </div>

      <!-- 筛选栏 -->
      <div class="filter-bar">
        <van-dropdown-menu>
          <van-dropdown-item v-model="activeStatus" :options="statusOptions" @change="loadOrders" />
        </van-dropdown-menu>
        <span class="total-count">共 {{ orders.length }} 条</span>
      </div>

      <!-- 工单列表 -->
      <div class="order-list" v-if="orders.length > 0">
        <div class="order-row" v-for="o in orders" :key="o.id" @click="onViewDetail(o.id)">
          <div class="order-main">
            <div class="order-top">
              <span class="order-no">{{ o.orderNo }}</span>
              <van-tag :color="statusMap[o.status]?.color" plain>{{ statusMap[o.status]?.text }}</van-tag>
            </div>
            <h4>{{ o.serviceItemName }}</h4>
            <div class="order-meta">
              <span>客户: {{ o.userName }}</span>
              <span v-if="o.userPhone">电话: {{ o.userPhone }}</span>
              <span class="amount">¥{{ o.amount }}</span>
            </div>
            <div class="order-meta">
              <span>服务人员: {{ o.workerName || '未分配' }}</span>
              <span>时间: {{ o.serviceTime ? new Date(o.serviceTime).toLocaleString() : '待定' }}</span>
            </div>
            <div class="order-meta" v-if="o.serviceAddress">
              <span>地址: {{ o.serviceAddress }}</span>
            </div>
          </div>
          <div class="order-action" v-if="o.status === 0">
            <van-button size="small" type="primary" round @click.stop="onAssign(o.id)">派单</van-button>
          </div>
        </div>
      </div>

      <van-empty v-if="orders.length === 0 && !loading" description="暂无工单" />
    </div>

    <!-- 派单选择器 -->
    <van-popup v-model:show="showAssign" round position="bottom" safe-area-inset-bottom>
      <van-picker
        title="选择服务人员"
        :columns="workerColumns"
        @confirm="onWorkerConfirm"
        @cancel="showAssign = false"
      />
    </van-popup>

    <!-- 订单详情弹窗 -->
    <van-popup v-model:show="showDetail" round position="bottom" :style="{ maxHeight: '80vh' }" safe-area-inset-bottom>
      <div class="detail-popup" v-if="detail">
        <div class="detail-header-bar">
          <h3>订单详情</h3>
          <van-icon name="cross" size="20" @click="showDetail = false" />
        </div>
        <van-cell-group inset>
          <van-cell title="订单号" :value="detail.orderNo" />
          <van-cell title="服务项目" :value="detail.serviceItemName" />
          <van-cell title="状态">
            <template #value>
              <van-tag :color="statusMap[detail.status]?.color" plain>{{ statusMap[detail.status]?.text }}</van-tag>
            </template>
          </van-cell>
          <van-cell title="客户" :value="detail.userName" />
          <van-cell v-if="detail.userPhone" title="联系电话" :value="detail.userPhone" />
          <van-cell title="服务人员" :value="detail.workerName || '未分配'" />
          <van-cell title="服务地址" :value="detail.serviceAddress || '未填写'" />
          <van-cell title="预约时间" :value="detail.serviceTime ? new Date(detail.serviceTime).toLocaleString() : '待定'" />
          <van-cell title="金额" :value="'¥' + detail.amount" />
          <van-cell v-if="detail.remark" title="备注" :value="detail.remark" />
          <van-cell v-if="detail.checkInTime" title="签到时间" :value="new Date(detail.checkInTime).toLocaleString()" />
          <van-cell v-if="detail.checkOutTime" title="签出时间" :value="new Date(detail.checkOutTime).toLocaleString()" />
          <van-cell v-if="detail.serviceRecord" title="服务记录" :value="detail.serviceRecord" />
          <van-cell v-if="detail.rating" title="评分" :value="detail.rating + ' 星'" />
          <van-cell v-if="detail.ratingContent" title="评价内容" :value="detail.ratingContent" />
        </van-cell-group>
      </div>
    </van-popup>
  </div>
</template>

<style scoped>
.orders-page { }
.page-card {
  background: #fff;
  border-radius: 12px;
  padding: 24px;
  box-shadow: 0 2px 8px rgba(0,0,0,0.04);
}
.card-header { margin-bottom: 16px; }
.card-header h3 { font-size: 20px; font-weight: 600; color: #1a1a2e; margin: 0 0 6px; }
.card-header p { font-size: 14px; color: #999; margin: 0; }

.filter-bar {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 16px;
}
.total-count { font-size: 14px; color: #999; }

.order-row {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding: 16px;
  border: 1px solid #f0f0f0;
  border-radius: 10px;
  margin-bottom: 10px;
  transition: all 0.2s;
  cursor: pointer;
}
.order-row:hover { border-color: #1890ff; box-shadow: 0 2px 8px rgba(24,144,255,0.1); }
.order-main { flex: 1; }
.order-top { display: flex; align-items: center; gap: 10px; margin-bottom: 6px; }
.order-no { font-size: 13px; color: #999; font-family: monospace; }
.order-main h4 { font-size: 16px; font-weight: 600; margin: 0 0 6px; color: #333; }
.order-meta { font-size: 13px; color: #666; display: flex; gap: 16px; margin-bottom: 4px; }
.amount { color: #ee0a24; font-weight: 600; }
.order-action { margin-left: 16px; }

.detail-popup { padding: 24px; max-height: 80vh; overflow-y: auto; }
.detail-header-bar { display: flex; justify-content: space-between; align-items: center; margin-bottom: 16px; }
.detail-header-bar h3 { font-size: 20px; font-weight: 600; margin: 0; }
</style>
