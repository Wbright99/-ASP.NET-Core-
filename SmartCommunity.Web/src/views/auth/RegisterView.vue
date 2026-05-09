<script setup lang="ts">
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { showToast } from 'vant'
import { register } from '@/api'

const router = useRouter()

const form = ref({
  username: '',
  password: '',
  confirmPassword: '',
  realName: '',
  phone: '',
  role: 2,
})

const roleOptions = [
  { text: '老人', value: 2 },
  { text: '家属', value: 3 },
  { text: '社区服务人员', value: 4 },
]
const showRolePicker = ref(false)
const roleText = ref('老人')

const onRegister = async () => {
  if (!form.value.username || !form.value.password || !form.value.realName || !form.value.phone) {
    showToast('请填写完整信息')
    return
  }
  if (form.value.password !== form.value.confirmPassword) {
    showToast('两次密码不一致')
    return
  }
  try {
    await register(form.value)
    showToast('注册成功，请登录')
    router.push('/login')
  } catch { /* handled */ }
}

const onRoleConfirm = ({ selectedOptions }: any) => {
  form.value.role = selectedOptions[0].value
  roleText.value = selectedOptions[0].text
  showRolePicker.value = false
}
</script>

<template>
  <div class="register-page">
    <van-nav-bar title="用户注册" left-arrow @click-left="router.back()" />
    <div class="register-form">
      <van-cell-group inset>
        <van-field v-model="form.username" label="用户名" placeholder="请输入用户名" clearable />
        <van-field v-model="form.realName" label="姓名" placeholder="请输入真实姓名" clearable />
        <van-field v-model="form.phone" label="手机号" placeholder="请输入手机号" type="tel" clearable />
        <van-field v-model="form.password" type="password" label="密码" placeholder="请输入密码" clearable />
        <van-field v-model="form.confirmPassword" type="password" label="确认密码" placeholder="请再次输入密码" clearable />
        <van-field v-model="roleText" label="角色" readonly clickable @click="showRolePicker = true" />
      </van-cell-group>
      <div class="register-btns">
        <van-button type="primary" block round size="large" @click="onRegister">注 册</van-button>
      </div>
    </div>
    <van-popup v-model:show="showRolePicker" round position="bottom">
      <van-picker :columns="roleOptions" @confirm="onRoleConfirm" @cancel="showRolePicker = false" />
    </van-popup>
  </div>
</template>

<style scoped>
.register-page { background: var(--bg-color); min-height: 100vh; }
.register-form { padding-top: 16px; }
.register-btns { padding: 24px 16px; }
</style>
