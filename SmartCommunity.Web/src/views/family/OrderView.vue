<script setup lang="ts">
import { ref, onMounted, computed } from 'vue'
import { getElderlyOrders, cancelOrder, payOrder } from '@/api'
import { showToast, showConfirmDialog, showLoadingToast } from 'vant'

const orders = ref<any[]>([])
const loading = ref(false)
const activeTab = ref(0)

const statusMap: Record<number, { text: string; color: string }> = {
  0: { text: '待派单', color: '#ff976a' },
  1: { text: '已派单', color: '#1989fa' },
  2: { text: '已接单', color: '#07c160' },
  3: { text: '服务中', color: '#7232dd' },
  4: { text: '已完成', color: '#969799' },
  5: { text: '已取消', color: '#c8c9cc' },
  6: { text: '已评价', color: '#969799' },
}

onMounted(loadOrders)

async function loadOrders() {
  loading.value = true
  try {
    const res = await getElderlyOrders()
    orders.value = res.data || []
  } catch {
    showToast('加载订单失败')
  } finally { loading.value = false }
}

const pendingOrders = computed(() => orders.value.filter(o => o.status <= 3))
const completedOrders = computed(() => orders.value.filter(o => o.status >= 4))

const onCancel = async (id: number) => {
  await showConfirmDialog({ title: '确认取消？' })
  try {
    await cancelOrder(id)
    showToast('已取消')
    loadOrders()
  } catch { /* */ }
}

const onPay = async (id: number) => {
  const toast = showLoadingToast('支付中...')
  try {
    await payOrder(id)
    toast.close()
    showToast({ type: 'success', message: '支付成功' })
    loadOrders()
  } catch { toast.close() }
}
</script>

<template>
  <div class="orders-page">
    <van-tabs v-model:active="activeTab" type="card" class="order-tabs">
      <van-tab :title="`进行中 (${pendingOrders.length})`">
        <van-pull-refresh v-model="loading" @refresh="loadOrders">
          <van-empty v-if="pendingOrders.length === 0 && !loading" description="暂无进行中的订单" />
          <div class="card" v-for="o in pendingOrders" :key="o.id">
            <div class="order-header">
              <span>{{ o.orderNo }}</span>
              <van-tag :color="statusMap[o.status]?.color" plain>{{ statusMap[o.status]?.text }}</van-tag>
            </div>
            <h3>{{ o.serviceItemName }}</h3>
            <p v-if="o.userName">服务对象: {{ o.userName }}</p>
            <p>时间: {{ o.serviceTime ? new Date(o.serviceTime).toLocaleString() : '待定' }}</p>
            <p>地址: {{ o.serviceAddress || '未填写' }}</p>
            <p v-if="o.workerName">服务人员: {{ o.workerName }}</p>
            <p class="amount">¥{{ o.amount }}</p>
            <div class="pay-status">
              <van-tag v-if="o.payStatus === 1" type="success" plain>已支付</van-tag>
              <van-tag v-else type="warning" plain>待支付</van-tag>
            </div>
            <div class="actions">
              <van-button v-if="o.status === 0" size="small" @click="onCancel(o.id)">取消</van-button>
              <van-button v-if="o.payStatus === 0 && o.status < 5" size="small" type="primary" @click="onPay(o.id)">代支付</van-button>
            </div>
          </div>
        </van-pull-refresh>
      </van-tab>
      <van-tab :title="`已完成 (${completedOrders.length})`">
        <van-pull-refresh v-model="loading" @refresh="loadOrders">
          <van-empty v-if="completedOrders.length === 0 && !loading" description="暂无已完成的订单" />
          <div class="card" v-for="o in completedOrders" :key="o.id">
            <div class="order-header">
              <span>{{ o.orderNo }}</span>
              <van-tag :color="statusMap[o.status]?.color" plain>{{ statusMap[o.status]?.text }}</van-tag>
            </div>
            <h3>{{ o.serviceItemName }}</h3>
            <p v-if="o.userName">服务对象: {{ o.userName }}</p>
            <p class="amount">¥{{ o.amount }}</p>
            <div class="actions" v-if="o.payStatus === 0">
              <van-button size="small" type="primary" @click="onPay(o.id)">代支付</van-button>
            </div>
          </div>
        </van-pull-refresh>
      </van-tab>
    </van-tabs>
  </div>
</template>

<style scoped>
.orders-page { padding-bottom: 80px; }
.order-tabs { margin: 12px; }
.order-header { display: flex; justify-content: space-between; align-items: center; margin-bottom: 8px; }
.order-header span:first-child { font-size: 13px; color: #999; }
.card { background: #fff; border-radius: 12px; padding: 18px 20px; margin: 12px; box-shadow: 0 2px 8px rgba(0,0,0,0.04); border: 1px solid #f0f0f0; }
.card h3 { font-size: 18px; margin-bottom: 6px; }
.card p { font-size: 14px; color: #666; margin-bottom: 4px; }
.card .amount { font-size: 20px; color: #ee0a24; font-weight: bold; margin-top: 8px; }
.pay-status { margin-top: 8px; }
.actions { display: flex; gap: 8px; justify-content: flex-end; margin-top: 12px; padding-top: 12px; border-top: 1px solid #f5f5f5; }
</style>
