<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { showToast, showLoadingToast } from 'vant'
import { getElderlyByFamily, getMyAlarms, bindByInviteCode } from '@/api'
import { useUserStore } from '@/store'

const router = useRouter()
const userStore = useUserStore()
const elderlyList = ref<any[]>([])
const alarms = ref<any[]>([])
const loading = ref(false)

// 绑定弹窗
const showBind = ref(false)
const inviteCode = ref('')
const bindLoading = ref(false)

onMounted(loadData)

async function loadData() {
  loading.value = true
  try {
    const [elderlyRes, alarmRes] = await Promise.all([
      getElderlyByFamily(userStore.user!.id),
      getMyAlarms(),
    ])
    elderlyList.value = elderlyRes.data
    alarms.value = alarmRes.data.filter((a: any) => !a.isHandled)
  } catch { /* */ }
  finally { loading.value = false }
}

const onBindByCode = async () => {
  if (!inviteCode.value.trim()) {
    showToast('请输入邀请码')
    return
  }
  bindLoading.value = true
  const toast = showLoadingToast('绑定中...')
  try {
    await bindByInviteCode({ inviteCode: inviteCode.value.trim(), relation: '家属' })
    toast.close()
    showToast({ type: 'success', message: '绑定成功！' })
    showBind.value = false
    inviteCode.value = ''
    loadData()
  } catch {
    toast.close()
  } finally {
    bindLoading.value = false
  }
}
</script>

<template>
  <div class="family-home">
    <div class="welcome-card">
      <div class="welcome-left">
        <h2>{{ userStore.user?.realName }}，您好</h2>
        <p>您关注的家人状态总览</p>
      </div>
      <van-button type="default" plain round size="small" @click="showBind = true" class="bind-btn">
        <van-icon name="link-o" /> 绑定老人
      </van-button>
    </div>

    <!-- 告警提醒 -->
    <van-notice-bar v-if="alarms.length > 0" left-icon="warning-o" color="#f5222d" background="#fff1f0" class="alarm-bar">
      有 {{ alarms.length }} 条未处理告警，请及时关注！
    </van-notice-bar>

    <!-- 家人列表 -->
    <div class="page-card">
      <div class="card-header">
        <h3>绑定的老人 ({{ elderlyList.length }})</h3>
      </div>
      <div class="elderly-grid" v-if="elderlyList.length > 0">
        <div class="elderly-card" v-for="e in elderlyList" :key="e.id">
          <div class="elderly-avatar">
            <van-icon name="contact" size="36" color="#1890ff" />
          </div>
          <div class="elderly-info">
            <h4>{{ e.userName }}</h4>
            <p><van-icon name="location-o" size="12" /> {{ e.address || '未填写地址' }}</p>
            <p v-if="e.phone"><van-icon name="phone-o" size="12" /> {{ e.phone }}</p>
            <p v-if="e.medicalHistory" class="medical"><van-icon name="notes-o" size="12" /> {{ e.medicalHistory }}</p>
          </div>
          <div class="elderly-actions">
            <van-button size="small" type="primary" plain @click="router.push(`/family/health/${e.id}`)">
              <van-icon name="like-o" /> 健康
            </van-button>
            <van-button size="small" type="warning" plain @click="router.push(`/family/zones/${e.id}`)">
              <van-icon name="shield-o" /> 安全
            </van-button>
          </div>
        </div>
      </div>
      <van-empty v-else description="暂未绑定老人，点击上方按钮绑定" image-size="100" />
    </div>

    <!-- 快捷入口 -->
    <div class="quick-grid">
      <div class="quick-card" @click="router.push('/family/booking')">
        <div class="quick-icon purple"><van-icon name="gem-o" size="28" /></div>
        <span>代预约服务</span>
      </div>
      <div class="quick-card" @click="router.push('/family/orders')">
        <div class="quick-icon blue"><van-icon name="orders-o" size="28" /></div>
        <span>订单管理</span>
      </div>
      <div class="quick-card" @click="router.push('/family/chat')">
        <div class="quick-icon green"><van-icon name="chat-o" size="28" /></div>
        <span>消息中心</span>
      </div>
      <div class="quick-card" @click="showBind = true">
        <div class="quick-icon orange"><van-icon name="link-o" size="28" /></div>
        <span>绑定老人</span>
      </div>
    </div>

    <!-- 绑定弹窗 -->
    <van-popup v-model:show="showBind" round position="center" :style="{ width: '90%', maxWidth: '420px' }" safe-area-inset-bottom>
      <div class="bind-popup">
        <div class="bind-popup-header">
          <h3>绑定老人</h3>
          <van-icon name="cross" size="20" @click="showBind = false" />
        </div>
        <div class="bind-popup-body">
          <div class="bind-tip">
            <van-icon name="info-o" color="#1890ff" size="18" />
            <p>请向老人索取6位邀请码，在下方输入即可绑定</p>
          </div>
          <van-field
            v-model="inviteCode"
            label="邀请码"
            placeholder="请输入6位邀请码"
            maxlength="6"
            clearable
            class="code-input"
          />
          <van-button type="primary" block round size="large" :loading="bindLoading" @click="onBindByCode" class="bind-submit">
            确认绑定
          </van-button>
        </div>
      </div>
    </van-popup>
  </div>
</template>

<style scoped>
.family-home { }
.welcome-card {
  background: linear-gradient(135deg, #667eea, #764ba2);
  border-radius: 16px;
  padding: 28px 32px;
  color: #fff;
  margin-bottom: 20px;
  display: flex;
  justify-content: space-between;
  align-items: center;
}
.welcome-left h2 { font-size: 24px; margin: 0 0 6px; }
.welcome-left p { font-size: 15px; opacity: 0.85; margin: 0; }
.bind-btn { color: #fff; border-color: rgba(255,255,255,0.5); }

.alarm-bar { margin-bottom: 16px; border-radius: 8px; }

.page-card {
  background: #fff;
  border-radius: 12px;
  padding: 24px;
  box-shadow: 0 2px 8px rgba(0,0,0,0.04);
  margin-bottom: 20px;
}
.card-header { margin-bottom: 16px; }
.card-header h3 { font-size: 18px; font-weight: 600; color: #1a1a2e; margin: 0; }

.elderly-grid {
  display: grid;
  grid-template-columns: repeat(auto-fill, minmax(340px, 1fr));
  gap: 16px;
}
.elderly-card {
  display: flex;
  align-items: flex-start;
  gap: 14px;
  padding: 18px;
  border: 1px solid #f0f0f0;
  border-radius: 12px;
  transition: all 0.2s;
}
.elderly-card:hover { border-color: #1890ff; box-shadow: 0 2px 8px rgba(24,144,255,0.1); }
.elderly-avatar {
  width: 52px;
  height: 52px;
  border-radius: 50%;
  background: #e6f7ff;
  display: flex;
  align-items: center;
  justify-content: center;
  flex-shrink: 0;
}
.elderly-info { flex: 1; min-width: 0; }
.elderly-info h4 { font-size: 17px; font-weight: 600; margin: 0 0 6px; color: #333; }
.elderly-info p { font-size: 13px; color: #999; margin: 0 0 4px; display: flex; align-items: center; gap: 4px; }
.elderly-info .medical { color: #fa8c16; font-size: 12px; }
.elderly-actions { display: flex; flex-direction: column; gap: 8px; flex-shrink: 0; }

.quick-grid {
  display: grid;
  grid-template-columns: repeat(4, 1fr);
  gap: 16px;
}
.quick-card {
  background: #fff;
  border-radius: 12px;
  padding: 24px;
  text-align: center;
  cursor: pointer;
  box-shadow: 0 2px 8px rgba(0,0,0,0.04);
  display: flex;
  flex-direction: column;
  align-items: center;
  gap: 10px;
  transition: transform 0.2s;
}
.quick-card:hover { transform: translateY(-3px); }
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
.quick-icon.green { background: #f6ffed; color: #52c41a; }
.quick-icon.purple { background: #f9f0ff; color: #722ed1; }
.quick-icon.orange { background: #fff7e6; color: #fa8c16; }

/* 绑定弹窗 */
.bind-popup { padding: 24px; }
.bind-popup-header {
  display: flex; justify-content: space-between; align-items: center;
  margin-bottom: 20px;
}
.bind-popup-header h3 { font-size: 20px; font-weight: 600; margin: 0; }
.bind-tip {
  display: flex; align-items: flex-start; gap: 8px;
  padding: 12px; background: #e6f7ff; border-radius: 8px; margin-bottom: 20px;
}
.bind-tip p { font-size: 14px; color: #1890ff; margin: 0; line-height: 1.5; }
.code-input { margin-bottom: 20px; }
.code-input :deep(.van-field__control) { font-size: 24px; letter-spacing: 8px; text-align: center; font-weight: bold; }
.bind-submit { font-size: 16px; }
</style>
