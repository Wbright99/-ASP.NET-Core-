<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { showToast, showLoadingToast, showConfirmDialog } from 'vant'
import { getAllElderly, updateUser, resetPassword, deleteUser, toggleUserActive } from '@/api'
import request from '@/utils/request'

const activeTab = ref(0)
const elderlyList = ref<any[]>([])
const allUsers = ref<any[]>([])
const loading = ref(false)

onMounted(loadData)

async function loadData() {
  loading.value = true
  try {
    const [elderlyRes, usersRes] = await Promise.all([
      getAllElderly().catch(() => ({ data: [] })),
      request.get('/user', { params: { pageSize: 100 } }).catch(() => ({ data: { items: [] } })),
    ])
    elderlyList.value = elderlyRes.data || []
    allUsers.value = usersRes.data?.items || []
  } catch { /* */ }
  finally { loading.value = false }
}

const getRoleName = (role: number) => {
  switch (role) {
    case 1: return '管理员'
    case 2: return '老人'
    case 3: return '家属'
    case 4: return '服务人员'
    default: return '未知'
  }
}

const getRoleType = (role: number) => {
  switch (role) {
    case 1: return 'danger'
    case 2: return 'primary'
    case 3: return 'warning'
    case 4: return 'success'
    default: return 'default'
  }
}

// 编辑用户
const showEdit = ref(false)
const editForm = ref<any>({ id: 0, realName: '', phone: '', email: '' })
const editLoading = ref(false)

const onEditUser = (user: any) => {
  editForm.value = { id: user.id, realName: user.realName, phone: user.phone || '', email: user.email || '' }
  showEdit.value = true
}

const onSubmitEdit = async () => {
  if (!editForm.value.realName.trim()) { showToast('请输入姓名'); return }
  editLoading.value = true
  const toast = showLoadingToast('保存中...')
  try {
    await updateUser(editForm.value.id, {
      realName: editForm.value.realName,
      phone: editForm.value.phone,
      email: editForm.value.email,
    })
    toast.close()
    showToast({ type: 'success', message: '保存成功' })
    showEdit.value = false
    loadData()
  } catch { toast.close() }
  finally { editLoading.value = false }
}

// 重置密码
const showResetPwd = ref(false)
const resetForm = ref({ userId: 0, userName: '', newPassword: '123456' })
const resetLoading = ref(false)

const onResetPassword = (user: any) => {
  resetForm.value = { userId: user.id, userName: user.realName, newPassword: '123456' }
  showResetPwd.value = true
}

const onSubmitReset = async () => {
  if (!resetForm.value.newPassword.trim()) { showToast('请输入新密码'); return }
  resetLoading.value = true
  const toast = showLoadingToast('重置中...')
  try {
    await resetPassword(resetForm.value.userId, { newPassword: resetForm.value.newPassword })
    toast.close()
    showToast({ type: 'success', message: '密码已重置为: ' + resetForm.value.newPassword })
    showResetPwd.value = false
  } catch { toast.close() }
  finally { resetLoading.value = false }
}

// 启用/禁用
const onToggleActive = async (user: any) => {
  const action = user.isActive ? '禁用' : '启用'
  await showConfirmDialog({ title: `确认${action}用户 ${user.realName}？` })
  const toast = showLoadingToast('操作中...')
  try {
    await toggleUserActive(user.id)
    toast.close()
    showToast({ type: 'success', message: `${action}成功` })
    loadData()
  } catch { toast.close() }
}

// 删除用户
const onDeleteUser = async (user: any) => {
  await showConfirmDialog({
    title: '确认删除',
    message: `确定要删除用户 ${user.realName}(${user.username}) 吗？此操作不可恢复！`,
    confirmButtonText: '确认删除',
    confirmButtonColor: '#ee0a24',
  })
  const toast = showLoadingToast('删除中...')
  try {
    await deleteUser(user.id)
    toast.close()
    showToast({ type: 'success', message: '已删除' })
    loadData()
  } catch { toast.close() }
}
</script>

<template>
  <div class="users-page">
    <div class="page-card">
      <div class="card-header">
        <h3>用户管理</h3>
        <p>管理系统中所有用户信息</p>
      </div>

      <van-tabs v-model:active="activeTab" type="card" class="user-tabs">
        <van-tab title="老人用户">
          <van-cell-group>
            <van-cell
              v-for="e in elderlyList"
              :key="e.id"
              :title="e.userName"
              :label="`地址: ${e.address || '未填写'} | 身份证: ${e.idCard || '未填写'}`"
              clickable
              @click="onEditUser(allUsers.find(u => u.id === e.userId) || { id: e.userId, realName: e.userName })"
            >
              <template #right-icon>
                <van-tag type="primary">老人</van-tag>
              </template>
            </van-cell>
          </van-cell-group>
          <van-empty v-if="elderlyList.length === 0 && !loading" description="暂无老人用户" />
        </van-tab>
        <van-tab title="全部用户">
          <van-cell-group>
            <van-cell
              v-for="u in allUsers"
              :key="u.id"
              :title="u.realName"
              :label="`用户名: ${u.username} | 手机: ${u.phone || '未填写'}`"
              clickable
              @click="onEditUser(u)"
            >
              <template #right-icon>
                <div class="user-actions-cell">
                  <van-tag :type="getRoleType(u.role)">{{ getRoleName(u.role) }}</van-tag>
                  <van-tag v-if="!u.isActive" type="default" plain>已禁用</van-tag>
                </div>
              </template>
            </van-cell>
          </van-cell-group>
          <van-empty v-if="allUsers.length === 0 && !loading" description="暂无用户" />
        </van-tab>
      </van-tabs>
    </div>

    <!-- 编辑用户弹窗 -->
    <van-popup v-model:show="showEdit" round position="bottom" :style="{ maxHeight: '85vh' }" safe-area-inset-bottom>
      <div class="popup-content">
        <div class="popup-header">
          <h3>编辑用户信息</h3>
          <van-icon name="cross" size="20" @click="showEdit = false" />
        </div>
        <van-cell-group inset>
          <van-field v-model="editForm.realName" label="姓名" placeholder="请输入姓名" clearable />
          <van-field v-model="editForm.phone" label="手机号" placeholder="请输入手机号" clearable type="tel" />
          <van-field v-model="editForm.email" label="邮箱" placeholder="请输入邮箱" clearable type="email" />
        </van-cell-group>
        <div class="popup-btns">
          <van-button type="primary" block round size="large" :loading="editLoading" @click="onSubmitEdit">保存</van-button>
        </div>
        <div class="popup-actions">
          <van-button plain type="warning" block round @click="onResetPassword(editForm)">重置密码</van-button>
          <van-button plain type="danger" block round @click="onToggleActive(allUsers.find(u => u.id === editForm.id))">
            {{ allUsers.find(u => u.id === editForm.id)?.isActive ? '禁用用户' : '启用用户' }}
          </van-button>
          <van-button plain type="danger" block round @click="onDeleteUser(editForm)">删除用户</van-button>
        </div>
      </div>
    </van-popup>

    <!-- 重置密码弹窗 -->
    <van-popup v-model:show="showResetPwd" round position="center" :style="{ width: '85%', maxWidth: '400px' }" safe-area-inset-bottom>
      <div class="popup-content">
        <div class="popup-header">
          <h3>重置密码</h3>
          <van-icon name="cross" size="20" @click="showResetPwd = false" />
        </div>
        <p class="reset-tip">为 <b>{{ resetForm.userName }}</b> 设置新密码</p>
        <van-field v-model="resetForm.newPassword" label="新密码" placeholder="请输入新密码" clearable />
        <div class="popup-btns">
          <van-button type="primary" block round size="large" :loading="resetLoading" @click="onSubmitReset">确认重置</van-button>
        </div>
      </div>
    </van-popup>
  </div>
</template>

<style scoped>
.users-page { }
.page-card {
  background: #fff;
  border-radius: 12px;
  padding: 24px;
  box-shadow: 0 2px 12px rgba(0,0,0,0.06);
}
.card-header { margin-bottom: 20px; }
.card-header h3 { font-size: 20px; font-weight: 600; color: #1a1a2e; margin: 0 0 6px; }
.card-header p { font-size: 14px; color: #999; margin: 0; }
.user-tabs { margin-top: 12px; }
.user-actions-cell { display: flex; gap: 6px; align-items: center; }

.popup-content { padding: 24px; }
.popup-header { display: flex; justify-content: space-between; align-items: center; margin-bottom: 20px; }
.popup-header h3 { font-size: 20px; font-weight: 600; margin: 0; }
.popup-btns { padding: 20px 0 12px; }
.popup-actions { display: flex; flex-direction: column; gap: 10px; padding-top: 12px; border-top: 1px solid #f0f0f0; }
.reset-tip { font-size: 14px; color: #666; margin: 0 0 16px; }
.reset-tip b { color: #1890ff; }
</style>
