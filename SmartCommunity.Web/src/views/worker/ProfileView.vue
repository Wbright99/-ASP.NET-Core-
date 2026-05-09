<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { useUserStore } from '@/store'
import { showConfirmDialog, showToast, showLoadingToast } from 'vant'
import { getMyWorkRecords, updateUser, changePassword } from '@/api'

const router = useRouter()
const userStore = useUserStore()
const totalOrders = ref(0)
const totalIncome = ref(0)

onMounted(async () => {
  try {
    const res = await getMyWorkRecords()
    const records = res.data || []
    totalOrders.value = records.length
    totalIncome.value = records.reduce((sum: number, r: any) => sum + (r.amount || 0), 0)
  } catch { /* */ }
})

// 编辑信息
const showEdit = ref(false)
const editForm = ref({ realName: '', phone: '', email: '' })
const editLoading = ref(false)

const onOpenEdit = () => {
  editForm.value = {
    realName: userStore.user?.realName || '',
    phone: userStore.user?.phone || '',
    email: userStore.user?.email || '',
  }
  showEdit.value = true
}

const onSubmitEdit = async () => {
  if (!editForm.value.realName.trim()) { showToast('请输入姓名'); return }
  editLoading.value = true
  const toast = showLoadingToast('保存中...')
  try {
    const res = await updateUser(userStore.user!.id, editForm.value)
    toast.close()
    showToast({ type: 'success', message: '保存成功' })
    showEdit.value = false
    userStore.user = { ...userStore.user!, ...res.data }
    localStorage.setItem('user', JSON.stringify(userStore.user))
  } catch { toast.close() }
  finally { editLoading.value = false }
}

// 修改密码
const showPwd = ref(false)
const pwdForm = ref({ oldPassword: '', newPassword: '', confirmPassword: '' })
const pwdLoading = ref(false)

const onOpenPwd = () => {
  pwdForm.value = { oldPassword: '', newPassword: '', confirmPassword: '' }
  showPwd.value = true
}

const onSubmitPwd = async () => {
  if (!pwdForm.value.oldPassword) { showToast('请输入原密码'); return }
  if (!pwdForm.value.newPassword || pwdForm.value.newPassword.length < 6) { showToast('新密码至少6位'); return }
  if (pwdForm.value.newPassword !== pwdForm.value.confirmPassword) { showToast('两次密码不一致'); return }
  pwdLoading.value = true
  const toast = showLoadingToast('修改中...')
  try {
    await changePassword({ oldPassword: pwdForm.value.oldPassword, newPassword: pwdForm.value.newPassword })
    toast.close()
    showToast({ type: 'success', message: '密码修改成功' })
    showPwd.value = false
  } catch { toast.close() }
  finally { pwdLoading.value = false }
}

const onLogout = async () => {
  await showConfirmDialog({ title: '确认退出登录？' })
  userStore.logout()
  router.push('/login')
}
</script>

<template>
  <div class="profile-page">
    <div class="user-header">
      <div class="avatar-circle">
        <van-icon name="manager" size="40" color="#07c160" />
      </div>
      <h2>{{ userStore.user?.realName }}</h2>
      <p>{{ userStore.user?.phone }}</p>
      <div class="header-stats">
        <div class="h-stat">
          <span class="h-stat-value">{{ totalOrders }}</span>
          <span class="h-stat-label">完成订单</span>
        </div>
        <div class="h-stat">
          <span class="h-stat-value">¥{{ totalIncome.toFixed(0) }}</span>
          <span class="h-stat-label">累计收入</span>
        </div>
      </div>
    </div>

    <van-cell-group inset style="margin-top:16px">
      <van-cell title="工作记录" is-link icon="orders-o" @click="router.push('/worker/records')" />
      <van-cell title="消息中心" is-link icon="chat-o" @click="router.push('/worker/chat')" />
      <van-cell title="修改信息" is-link icon="edit" @click="onOpenEdit" />
      <van-cell title="修改密码" is-link icon="lock" @click="onOpenPwd" />
      <van-cell title="关于我们" is-link icon="info-o" />
    </van-cell-group>
    <div style="padding:24px 16px">
      <van-button type="danger" block round size="large" @click="onLogout">退出登录</van-button>
    </div>

    <!-- 编辑信息弹窗 -->
    <van-popup v-model:show="showEdit" round position="bottom" safe-area-inset-bottom>
      <div style="padding: 24px">
        <h3 style="margin: 0 0 20px; text-align: center">修改个人信息</h3>
        <van-cell-group inset>
          <van-field v-model="editForm.realName" label="姓名" placeholder="请输入姓名" clearable />
          <van-field v-model="editForm.phone" label="手机号" placeholder="请输入手机号" clearable type="tel" />
          <van-field v-model="editForm.email" label="邮箱" placeholder="请输入邮箱" clearable type="email" />
        </van-cell-group>
        <van-button type="primary" block round size="large" :loading="editLoading" @click="onSubmitEdit" style="margin-top: 20px">保存</van-button>
      </div>
    </van-popup>

    <!-- 修改密码弹窗 -->
    <van-popup v-model:show="showPwd" round position="bottom" safe-area-inset-bottom>
      <div style="padding: 24px">
        <h3 style="margin: 0 0 20px; text-align: center">修改密码</h3>
        <van-cell-group inset>
          <van-field v-model="pwdForm.oldPassword" type="password" label="原密码" placeholder="请输入原密码" clearable />
          <van-field v-model="pwdForm.newPassword" type="password" label="新密码" placeholder="至少6位" clearable />
          <van-field v-model="pwdForm.confirmPassword" type="password" label="确认密码" placeholder="再次输入新密码" clearable />
        </van-cell-group>
        <van-button type="primary" block round size="large" :loading="pwdLoading" @click="onSubmitPwd" style="margin-top: 20px">确认修改</van-button>
      </div>
    </van-popup>
  </div>
</template>

<style scoped>
.profile-page { padding-bottom: 80px; }
.user-header {
  background: linear-gradient(135deg, #07c160, #1989fa);
  color: #fff;
  text-align: center;
  padding: 32px 20px 24px;
  border-radius: 0 0 20px 20px;
}
.avatar-circle {
  width: 72px;
  height: 72px;
  border-radius: 50%;
  background: rgba(255,255,255,0.25);
  display: flex;
  align-items: center;
  justify-content: center;
  margin: 0 auto 12px;
}
.user-header h2 { font-size: 22px; margin: 0 0 4px; }
.user-header p { font-size: 14px; opacity: 0.8; margin: 0 0 16px; }
.header-stats { display: flex; justify-content: center; gap: 48px; }
.h-stat { text-align: center; }
.h-stat-value { display: block; font-size: 22px; font-weight: bold; }
.h-stat-label { display: block; font-size: 12px; opacity: 0.8; margin-top: 2px; }
</style>
