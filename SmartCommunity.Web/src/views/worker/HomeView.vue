<script setup lang="ts">
import { ref, onMounted, computed } from 'vue'
import { useRouter } from 'vue-router'
import { showToast, showLoadingToast, showConfirmDialog } from 'vant'
import { getWorkerOrders, getAvailableOrders, acceptOrder, getUnhandledAlarms, getMyWorkRecords, handleAlarm } from '@/api'
import { useUserStore } from '@/store'

const router = useRouter()
const userStore = useUserStore()
const orders = ref<any[]>([])
const availableOrders = ref<any[]>([])
const alarms = ref<any[]>([])
const records = ref<any[]>([])
const loading = ref(false)
const activeTab = ref(0)

const statusMap: Record<number, { text: string; color: string }> = {
  0: { text: '待派单', color: '#ff976a' },
  1: { text: '待接单', color: '#1989fa' },
  2: { text: '已接单', color: '#07c160' },
  3: { text: '服务中', color: '#7232dd' },
  4: { text: '已完成', color: '#969799' },
  5: { text: '已取消', color: '#c8c9cc' },
}

onMounted(loadData)

async function loadData() {
  loading.value = true
  try {
    const [orderRes, availRes, alarmRes, recordRes] = await Promise.all([
      getWorkerOrders().catch(() => ({ data: [] })),
      getAvailableOrders().catch(() => ({ data: [] })),
      getUnhandledAlarms().catch(() => ({ data: [] })),
      getMyWorkRecords().catch(() => ({ data: [] })),
    ])
    orders.value = orderRes.data || []
    availableOrders.value = availRes.data || []
    alarms.value = alarmRes.data || []
    records.value = recordRes.data || []
  } catch { /* */ }
  finally { loading.value = false }
}

const onAccept = async (id: number) => {
  try {
    await acceptOrder(id)
    showToast('接单成功')
    loadData()
  } catch { /* */ }
}

const onGrab = async (id: number) => {
  await showConfirmDialog({ title: '确认抢单？', message: '抢单后将由您负责此服务' })
  const toast = showLoadingToast('抢单中...')
  try {
    await acceptOrder(id)
    toast.close()
    showToast({ type: 'success', message: '抢单成功！' })
    loadData()
  } catch { toast.close() }
}

const showHandleRemark = ref(false)
const handleAlarmId = ref(0)
const handleRemarkText = ref('')

const onHandleAlarm = (alarm: any) => {
  handleAlarmId.value = alarm.id
  handleRemarkText.value = ''
  showHandleRemark.value = true
}

const onSubmitHandleRemark = async () => {
  const toast = showLoadingToast('处理中...')
  try {
    await handleAlarm(handleAlarmId.value, { handlerRemark: handleRemarkText.value || '已处理' })
    toast.close()
    showToast({ type: 'success', message: '告警已处理' })
    showHandleRemark.value = false
    loadData()
  } catch {
    toast.close()
  }
}

const pendingOrders = computed(() => orders.value.filter(o => o.status <= 2))
const inProgressOrders = computed(() => orders.value.filter(o => o.status === 3))
const totalIncome = computed(() => records.value.reduce((sum, r) => sum + (r.amount || 0), 0))
const todayOrders = computed(() => {
  const today = new Date().toDateString()
  return orders.value.filter(o => o.serviceTime && new Date(o.serviceTime).toDateString() === today).length
})
</script>

<template>
  <div class="worker-home">
    <!-- 欢迎卡片 -->
    <div class="welcome-card">
      <div class="welcome-left">
        <h2>{{ userStore.user?.realName }}，辛苦了</h2>
        <p>今日待处理 <b>{{ pendingOrders.length }}</b> 单，服务中 <b>{{ inProgressOrders.length }}</b> 单</p>
      </div>
      <div class="welcome-stats">
        <div class="stat-item">
          <span class="stat-value">¥{{ totalIncome.toFixed(0) }}</span>
          <span class="stat-label">累计收入</span>
        </div>
        <div class="stat-item">
          <span class="stat-value">{{ records.length }}</span>
          <span class="stat-label">完成订单</span>
        </div>
      </div>
    </div>

    <!-- 告警提醒 -->
    <van-notice-bar v-if="alarms.length > 0" left-icon="warning-o" color="#ee0a24" background="#fff0f0" class="alarm-bar">
      有 {{ alarms.length }} 条待处理紧急告警！
    </van-notice-bar>

    <van-tabs v-model:active="activeTab" class="worker-tabs">
      <!-- 待处理工单 -->
      <van-tab title="待处理">
        <van-pull-refresh v-model="loading" @refresh="loadData">
          <div class="order-card" v-for="o in pendingOrders" :key="o.id" @click="router.push(`/worker/order/${o.id}`)">
            <div class="order-header">
              <span class="order-no">{{ o.orderNo }}</span>
              <van-tag :color="statusMap[o.status]?.color" plain>{{ statusMap[o.status]?.text }}</van-tag>
            </div>
            <h3>{{ o.serviceItemName }}</h3>
            <div class="order-detail">
              <p><van-icon name="contact" size="14" /> 客户: {{ o.userName }}</p>
              <p><van-icon name="clock-o" size="14" /> 时间: {{ o.serviceTime ? new Date(o.serviceTime).toLocaleString() : '待定' }}</p>
              <p><van-icon name="location-o" size="14" /> 地址: {{ o.serviceAddress || '未填写' }}</p>
            </div>
            <div class="order-footer">
              <span class="order-amount">¥{{ o.amount }}</span>
              <van-button v-if="o.status === 1" size="small" type="primary" round @click.stop="onAccept(o.id)">接单</van-button>
              <van-button v-else size="small" plain round @click.stop="router.push(`/worker/order/${o.id}`)">查看详情</van-button>
            </div>
          </div>
          <van-empty v-if="pendingOrders.length === 0 && !loading" description="暂无待处理工单" image-size="80" />
        </van-pull-refresh>
      </van-tab>

      <!-- 全部工单 -->
      <van-tab title="全部工单">
        <van-pull-refresh v-model="loading" @refresh="loadData">
          <div class="order-card" v-for="o in orders" :key="o.id" @click="router.push(`/worker/order/${o.id}`)">
            <div class="order-header">
              <span class="order-no">{{ o.orderNo }}</span>
              <van-tag :color="statusMap[o.status]?.color" plain>{{ statusMap[o.status]?.text }}</van-tag>
            </div>
            <h3>{{ o.serviceItemName }}</h3>
            <div class="order-detail">
              <p><van-icon name="contact" size="14" /> {{ o.userName }}</p>
            </div>
            <div class="order-footer">
              <span class="order-amount">¥{{ o.amount }}</span>
              <span class="order-time">{{ o.serviceTime ? new Date(o.serviceTime).toLocaleDateString() : '' }}</span>
            </div>
          </div>
          <van-empty v-if="orders.length === 0 && !loading" description="暂无工单" image-size="80" />
        </van-pull-refresh>
      </van-tab>

      <!-- 可抢单 -->
      <van-tab :title="`可抢单 (${availableOrders.length})`">
        <van-pull-refresh v-model="loading" @refresh="loadData">
          <div class="order-card grab-card" v-for="o in availableOrders" :key="o.id">
            <div class="order-header">
              <span class="order-no">{{ o.orderNo }}</span>
              <van-tag color="#ee0a24" plain>可抢单</van-tag>
            </div>
            <h3>{{ o.serviceItemName }}</h3>
            <div class="order-detail">
              <p><van-icon name="contact" size="14" /> 客户: {{ o.userName }}</p>
              <p><van-icon name="clock-o" size="14" /> 时间: {{ o.serviceTime ? new Date(o.serviceTime).toLocaleString() : '待定' }}</p>
              <p><van-icon name="location-o" size="14" /> 地址: {{ o.serviceAddress || '未填写' }}</p>
            </div>
            <div class="order-footer">
              <span class="order-amount">¥{{ o.amount }}</span>
              <van-button size="small" type="danger" round @click="onGrab(o.id)">抢单</van-button>
            </div>
          </div>
          <van-empty v-if="availableOrders.length === 0 && !loading" description="暂无可抢单" image-size="80" />
        </van-pull-refresh>
      </van-tab>

      <!-- 告警列表 -->
      <van-tab :title="`告警 (${alarms.length})`">
        <van-pull-refresh v-model="loading" @refresh="loadData">
          <div class="alarm-card" v-for="a in alarms" :key="a.id">
            <div class="alarm-header">
              <van-icon name="warning-o" size="20" color="#ee0a24" />
              <span class="alarm-type">{{ a.alarmType === 1 ? 'SOS呼叫' : a.alarmType === 2 ? '异常检测' : '其他告警' }}</span>
              <van-tag :type="a.alarmLevel === 3 ? 'danger' : a.alarmLevel === 2 ? 'warning' : 'primary'" plain size="mini">
                {{ a.alarmLevel === 3 ? '紧急' : a.alarmLevel === 2 ? '重要' : '一般' }}
              </van-tag>
              <span class="alarm-time">{{ a.createdAt ? new Date(a.createdAt).toLocaleString() : '' }}</span>
            </div>
            <p class="alarm-content">{{ a.content || '无详细描述' }}</p>
            <p class="alarm-user" v-if="a.userName">告警用户: {{ a.userName }}</p>
            <p class="alarm-user" v-if="a.location">位置: {{ a.location }}</p>
            <div class="alarm-actions">
              <van-button size="small" type="danger" round @click="onHandleAlarm(a)">处理告警</van-button>
            </div>
          </div>
          <van-empty v-if="alarms.length === 0 && !loading" description="暂无待处理告警" image-size="80" />
        </van-pull-refresh>
      </van-tab>
    </van-tabs>

    <!-- 快捷操作 -->
    <div class="quick-bar">
      <div class="quick-btn" @click="router.push('/worker/records')">
        <van-icon name="orders-o" size="22" color="#1890ff" />
        <span>工作记录</span>
      </div>
      <div class="quick-btn" @click="router.push('/worker/chat')">
        <van-icon name="chat-o" size="22" color="#07c160" />
        <span>消息中心</span>
      </div>
      <div class="quick-btn" @click="router.push('/worker/profile')">
        <van-icon name="manager-o" size="22" color="#fa8c16" />
        <span>个人中心</span>
      </div>
    </div>

    <!-- 处理告警弹窗 -->
    <van-dialog v-model:show="showHandleRemark" title="处理告警" show-cancel-button @confirm="onSubmitHandleRemark">
      <div style="padding:16px">
        <van-field v-model="handleRemarkText" type="textarea" placeholder="请输入处理备注（可选）" rows="3" autosize />
      </div>
    </van-dialog>
  </div>
</template>

<style scoped>
.worker-home { padding-bottom: 80px; }

.welcome-card {
  background: linear-gradient(135deg, #07c160, #1989fa);
  border-radius: 16px;
  padding: 24px 28px;
  color: #fff;
  margin-bottom: 16px;
  display: flex;
  justify-content: space-between;
  align-items: center;
}
.welcome-left h2 { font-size: 22px; margin: 0 0 8px; }
.welcome-left p { font-size: 14px; opacity: 0.9; margin: 0; }
.welcome-left b { font-size: 18px; }
.welcome-stats { display: flex; gap: 24px; }
.stat-item { text-align: center; }
.stat-value { display: block; font-size: 22px; font-weight: bold; }
.stat-label { display: block; font-size: 12px; opacity: 0.8; margin-top: 2px; }

.alarm-bar { margin-bottom: 16px; border-radius: 8px; }
.worker-tabs { margin-bottom: 16px; }

.order-card {
  background: #fff;
  border-radius: 12px;
  padding: 18px 20px;
  margin: 12px;
  box-shadow: 0 2px 8px rgba(0,0,0,0.04);
  border: 1px solid #f0f0f0;
  cursor: pointer;
  transition: all 0.2s;
}
.order-card:hover { border-color: #1890ff; box-shadow: 0 2px 12px rgba(24,144,255,0.1); }
.grab-card { border-color: #ffccc7; }
.grab-card:hover { border-color: #ee0a24; box-shadow: 0 2px 12px rgba(238,10,36,0.15); }
.order-header { display: flex; justify-content: space-between; align-items: center; margin-bottom: 10px; }
.order-no { font-size: 13px; color: #999; font-family: monospace; }
.order-card h3 { font-size: 17px; font-weight: 600; margin: 0 0 10px; color: #333; }
.order-detail p { font-size: 13px; color: #666; margin: 0 0 6px; display: flex; align-items: center; gap: 6px; }
.order-footer {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-top: 12px;
  padding-top: 12px;
  border-top: 1px solid #f5f5f5;
}
.order-amount { font-size: 20px; font-weight: bold; color: #ee0a24; }
.order-time { font-size: 13px; color: #999; }

/* 告警卡片 */
.alarm-card {
  background: #fff;
  border-radius: 12px;
  padding: 16px 20px;
  margin: 12px;
  border-left: 4px solid #ee0a24;
  box-shadow: 0 2px 8px rgba(0,0,0,0.04);
}
.alarm-header { display: flex; align-items: center; gap: 8px; margin-bottom: 10px; }
.alarm-type { font-size: 15px; font-weight: 600; color: #ee0a24; }
.alarm-time { font-size: 12px; color: #999; margin-left: auto; }
.alarm-content { font-size: 14px; color: #666; margin: 0 0 6px; }
.alarm-user { font-size: 13px; color: #999; margin: 0 0 10px; }
.alarm-actions { display: flex; justify-content: flex-end; }

.quick-bar {
  display: flex;
  gap: 12px;
  background: #fff;
  border-radius: 12px;
  padding: 16px;
  box-shadow: 0 2px 8px rgba(0,0,0,0.04);
}
.quick-btn {
  flex: 1;
  display: flex;
  flex-direction: column;
  align-items: center;
  gap: 8px;
  padding: 14px;
  border-radius: 10px;
  background: #fafafa;
  cursor: pointer;
  transition: all 0.2s;
}
.quick-btn:hover { background: #e6f7ff; transform: translateY(-2px); }
.quick-btn span { font-size: 13px; color: #666; }
</style>
