<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { useUserStore } from '@/store'
import { showToast, showConfirmDialog, showLoadingToast } from 'vant'
import { getElderlyByUserId, generateInviteCode, updateUser, changePassword } from '@/api'

const router = useRouter()
const userStore = useUserStore()
const elderlyProfile = ref<any>(null)
const inviteCode = ref('')
const codeLoading = ref(false)

onMounted(async () => {
  try {
    const res = await getElderlyByUserId(userStore.user!.id)
    elderlyProfile.value = res.data
    inviteCode.value = res.data.inviteCode || ''
  } catch { /* */ }
})

const onGenerateCode = async () => {
  codeLoading.value = true
  const toast = showLoadingToast('生成中...')
  try {
    const res = await generateInviteCode(userStore.user!.id)
    inviteCode.value = res.data
    toast.close()
    showToast({ type: 'success', message: '邀请码已生成' })
  } catch { toast.close() }
  finally { codeLoading.value = false }
}

const copyCode = () => {
  if (inviteCode.value) {
    navigator.clipboard.writeText(inviteCode.value)
    showToast({ type: 'success', message: '已复制到剪贴板' })
  }
}

// 编辑个人信息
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
    // 更新store中的用户信息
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
    <!-- 用户头部 -->
    <div class="user-header">
      <van-icon name="contact" size="56" color="#fff" />
      <h2>{{ userStore.user?.realName }}</h2>
      <p>{{ userStore.user?.phone }}</p>
    </div>

    <!-- 邀请码卡片 -->
    <div class="invite-card" v-if="elderlyProfile">
      <div class="invite-header">
        <h3><van-icon name="label-o" /> 我的邀请码</h3>
        <van-button plain type="primary" size="mini" :loading="codeLoading" @click="onGenerateCode">
          {{ inviteCode ? '刷新' : '生成' }}
        </van-button>
      </div>
      <div class="invite-code" v-if="inviteCode" @click="copyCode">
        <span class="code-text">{{ inviteCode }}</span>
        <van-icon name="copy" size="18" color="#1890ff" />
      </div>
      <p class="invite-tip">将此邀请码分享给家属，即可实现绑定</p>
    </div>

    <van-cell-group inset style="margin-top:16px">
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
  background: linear-gradient(135deg, #667eea, #764ba2);
  color: #fff; text-align: center; padding: 32px 20px 24px;
  border-radius: 0 0 20px 20px;
}
.user-header h2 { font-size: 22px; margin: 12px 0 4px; }
.user-header p { font-size: 14px; opacity: 0.8; }

.invite-card {
  background: #fff;
  border-radius: 12px;
  padding: 20px;
  margin: 16px;
  box-shadow: 0 2px 8px rgba(0,0,0,0.06);
}
.invite-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 16px;
}
.invite-header h3 {
  font-size: 16px;
  font-weight: 600;
  margin: 0;
  display: flex;
  align-items: center;
  gap: 6px;
}
.invite-code {
  display: flex;
  align-items: center;
  justify-content: center;
  gap: 12px;
  padding: 16px;
  background: #f5f7fa;
  border-radius: 10px;
  cursor: pointer;
  transition: background 0.2s;
  margin-bottom: 12px;
}
.invite-code:hover { background: #e6f7ff; }
.code-text {
  font-size: 32px;
  font-weight: bold;
  letter-spacing: 8px;
  color: #1890ff;
  font-family: monospace;
}
.invite-tip {
  font-size: 13px;
  color: #999;
  text-align: center;
  margin: 0;
}
</style>
