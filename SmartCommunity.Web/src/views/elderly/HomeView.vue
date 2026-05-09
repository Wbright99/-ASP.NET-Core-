<script setup lang="ts">
import { ref, onMounted, computed } from 'vue'
import { useRouter } from 'vue-router'
import { showToast, showConfirmDialog } from 'vant'
import { sosAlarm, getLatestHealth, getMyOrders, getElderlyByUserId } from '@/api'
import { useUserStore } from '@/store'

const router = useRouter()
const userStore = useUserStore()
const latestHealth = ref<any>(null)
const pendingOrders = ref(0)
const sosLoading = ref(false)
const inviteCode = ref('')

const greeting = computed(() => {
  const h = new Date().getHours()
  if (h < 6) return '夜深了，注意休息'
  if (h < 9) return '早上好'
  if (h < 12) return '上午好'
  if (h < 14) return '中午好'
  if (h < 18) return '下午好'
  if (h < 22) return '晚上好'
  return '夜深了，注意休息'
})

onMounted(async () => {
  try {
    const [ordersRes, elderlyRes] = await Promise.all([
      getMyOrders(),
      getElderlyByUserId(userStore.user!.id).catch(() => null),
    ])
    pendingOrders.value = ordersRes.data.filter((o: any) => o.status <= 2).length
    if (elderlyRes?.data?.id) {
      inviteCode.value = elderlyRes.data.inviteCode || ''
      const healthRes = await getLatestHealth(elderlyRes.data.id).catch(() => null)
      if (healthRes?.data) latestHealth.value = healthRes.data
    }
  } catch { /* */ }
})

const onSOS = async () => {
  await showConfirmDialog({
    title: '紧急呼叫',
    message: '确定要发起SOS紧急呼叫吗？将通知家属和服务人员。',
    confirmButtonText: '立即呼叫',
    confirmButtonColor: '#ee0a24',
  })
  sosLoading.value = true
  try {
    await sosAlarm({ content: '老人发起紧急SOS呼叫' })
    showToast({ type: 'success', message: 'SOS已发送，救援即将到达' })
  } catch {
    showToast('发送失败，请直接拨打120')
  } finally {
    sosLoading.value = false
  }
}
</script>

<template>
  <div class="elderly-home">
    <!-- 问候区 -->
    <div class="welcome-card">
      <div class="welcome-text">
        <h2>{{ userStore.user?.realName }}，{{ greeting }}！</h2>
        <p>今天感觉怎么样？如有需要帮助，请随时联系我们。</p>
      </div>
      <div class="sos-wrapper">
        <button class="sos-button" :disabled="sosLoading" @click="onSOS">
          <van-icon name="warning-o" size="32" />
          <span>SOS</span>
        </button>
        <p class="sos-hint">紧急呼叫</p>
      </div>
    </div>

    <!-- 快捷入口 -->
    <div class="quick-grid">
      <div class="quick-card" @click="router.push('/elderly/services')">
        <div class="quick-icon blue"><van-icon name="apps-o" size="28" /></div>
        <span>服务超市</span>
      </div>
      <div class="quick-card" @click="router.push('/elderly/health')">
        <div class="quick-icon green"><van-icon name="like-o" size="28" /></div>
        <span>健康数据</span>
      </div>
      <div class="quick-card" @click="router.push('/elderly/orders')">
        <div class="quick-icon orange">
          <van-badge :content="pendingOrders > 0 ? pendingOrders : undefined" :max="9">
            <van-icon name="orders-o" size="28" />
          </van-badge>
        </div>
        <span>我的订单</span>
      </div>
      <div class="quick-card" @click="router.push('/elderly/chat')">
        <div class="quick-icon purple"><van-icon name="chat-o" size="28" /></div>
        <span>消息中心</span>
      </div>
    </div>

    <!-- 健康概览 -->
    <div class="page-card">
      <div class="card-header">
        <h3>健康概览</h3>
        <van-button plain type="primary" size="mini" @click="router.push('/elderly/health')">查看详情</van-button>
      </div>
      <div class="health-grid" v-if="latestHealth">
        <div class="health-item">
          <van-icon name="like" size="24" color="#ee0a24" />
          <div>
            <span class="h-value">{{ latestHealth.heartRate || '--' }}</span>
            <span class="h-label">心率 bpm</span>
          </div>
        </div>
        <div class="health-item">
          <van-icon name="umbrella-circle" size="24" color="#1890ff" />
          <div>
            <span class="h-value">{{ latestHealth.bloodPressureHigh || '--' }}/{{ latestHealth.bloodPressureLow || '--' }}</span>
            <span class="h-label">血压 mmHg</span>
          </div>
        </div>
        <div class="health-item">
          <van-icon name="smile" size="24" color="#fa8c16" />
          <div>
            <span class="h-value">{{ latestHealth.bloodSugar || '--' }}</span>
            <span class="h-label">血糖 mmol/L</span>
          </div>
        </div>
        <div class="health-item">
          <van-icon name="fire" size="24" color="#07c160" />
          <div>
            <span class="h-value">{{ latestHealth.bodyTemperature || '--' }}</span>
            <span class="h-label">体温 ℃</span>
          </div>
        </div>
        <div class="health-item">
          <van-icon name="stop-circle" size="24" color="#722ed1" />
          <div>
            <span class="h-value">{{ latestHealth.bloodOxygen || '--' }}%</span>
            <span class="h-label">血氧</span>
          </div>
        </div>
      </div>
      <van-empty v-else description="暂无健康数据，请先上传" image-size="80" />
    </div>

    <!-- 邀请码卡片 -->
    <div class="page-card invite-section" v-if="inviteCode">
      <div class="card-header">
        <h3>邀请码</h3>
        <van-button plain type="primary" size="mini" @click="router.push('/elderly/profile')">管理</van-button>
      </div>
      <div class="invite-display" @click="() => { navigator.clipboard.writeText(inviteCode); showToast({ type: 'success', message: '已复制' }) }">
        <span class="invite-code">{{ inviteCode }}</span>
        <p class="invite-hint">点击复制，分享给家属即可绑定</p>
      </div>
    </div>
  </div>
</template>

<style scoped>
.elderly-home { }

.welcome-card {
  background: linear-gradient(135deg, #667eea, #764ba2);
  border-radius: 16px;
  padding: 28px 32px;
  color: #fff;
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 20px;
}
.welcome-text h2 { font-size: 26px; margin: 0 0 8px; }
.welcome-text p { font-size: 15px; opacity: 0.85; margin: 0; }

.sos-wrapper { text-align: center; }
.sos-button {
  width: 110px;
  height: 110px;
  border-radius: 50%;
  background: linear-gradient(135deg, #ff4444, #ee0a24);
  border: 5px solid rgba(255,255,255,0.3);
  color: #fff;
  font-size: 22px;
  font-weight: bold;
  box-shadow: 0 6px 24px rgba(238,10,36,0.5);
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  gap: 4px;
  cursor: pointer;
  transition: transform 0.15s;
}
.sos-button:active { transform: scale(0.93); }
.sos-hint { color: rgba(255,255,255,0.9); font-size: 13px; margin-top: 8px; }

.quick-grid {
  display: grid;
  grid-template-columns: repeat(4, 1fr);
  gap: 16px;
  margin-bottom: 20px;
}
.quick-card {
  background: #fff;
  border-radius: 12px;
  padding: 20px;
  text-align: center;
  cursor: pointer;
  box-shadow: 0 2px 8px rgba(0,0,0,0.04);
  transition: transform 0.2s, box-shadow 0.2s;
  display: flex;
  flex-direction: column;
  align-items: center;
  gap: 10px;
}
.quick-card:hover {
  transform: translateY(-3px);
  box-shadow: 0 4px 16px rgba(0,0,0,0.1);
}
.quick-card span { font-size: 14px; color: #666; }
.quick-icon {
  width: 52px;
  height: 52px;
  border-radius: 14px;
  display: flex;
  align-items: center;
  justify-content: center;
}
.quick-icon.blue { background: #e6f7ff; color: #1890ff; }
.quick-icon.green { background: #f6ffed; color: #07c160; }
.quick-icon.orange { background: #fff7e6; color: #fa8c16; }
.quick-icon.purple { background: #f9f0ff; color: #722ed1; }

.page-card {
  background: #fff;
  border-radius: 12px;
  padding: 24px;
  box-shadow: 0 2px 8px rgba(0,0,0,0.04);
}
.card-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 16px;
}
.card-header h3 { font-size: 18px; font-weight: 600; color: #1a1a2e; margin: 0; }

.health-grid {
  display: grid;
  grid-template-columns: repeat(5, 1fr);
  gap: 12px;
}
.health-item {
  display: flex;
  align-items: center;
  gap: 12px;
  padding: 16px;
  background: #fafafa;
  border-radius: 10px;
}
.h-value {
  display: block;
  font-size: 20px;
  font-weight: bold;
  color: #333;
}
.h-label {
  display: block;
  font-size: 12px;
  color: #999;
  margin-top: 2px;
}

.invite-section { margin-top: 16px; }
.invite-display {
  text-align: center;
  padding: 16px;
  background: #f5f7fa;
  border-radius: 10px;
  cursor: pointer;
  transition: background 0.2s;
}
.invite-display:hover { background: #e6f7ff; }
.invite-code {
  font-size: 32px;
  font-weight: bold;
  letter-spacing: 6px;
  color: #1890ff;
  font-family: monospace;
}
.invite-hint { font-size: 13px; color: #999; margin: 8px 0 0; }
</style>
