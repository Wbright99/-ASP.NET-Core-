<script setup lang="ts">
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { showToast, showLoadingToast } from 'vant'
import { login } from '@/api'
import { useUserStore } from '@/store'

const router = useRouter()
const userStore = useUserStore()

const username = ref('')
const password = ref('')
const loading = ref(false)

const onLogin = async () => {
  if (!username.value || !password.value) {
    showToast('请输入用户名和密码')
    return
  }
  loading.value = true
  const toast = showLoadingToast({ message: '登录中...', forbidClick: true })
  try {
    const res = await login({ username: username.value, password: password.value })
    userStore.setLogin(res.data.token, res.data.user)
    toast.close()
    showToast({ type: 'success', message: '登录成功' })
    const role = res.data.user.role
    if (role === 1) router.push('/admin/home')
    else if (role === 2) router.push('/elderly/home')
    else if (role === 3) router.push('/family/home')
    else if (role === 4) router.push('/worker/home')
  } catch {
    toast.close()
  } finally {
    loading.value = false
  }
}
</script>

<template>
  <div class="login-page">
    <div class="login-container">
      <!-- 左侧装饰 -->
      <div class="login-left">
        <div class="left-content">
          <van-icon name="wap-home" size="64" color="#fff" />
          <h1>智慧社区<br/>助老服务系统</h1>
          <p>让关爱触手可及，让服务温暖到家</p>
          <div class="features">
            <div class="feature-item"><van-icon name="bell" /><span>紧急SOS呼叫</span></div>
            <div class="feature-item"><van-icon name="like-o" /><span>健康实时监护</span></div>
            <div class="feature-item"><van-icon name="apps-o" /><span>便捷服务预约</span></div>
            <div class="feature-item"><van-icon name="chat-o" /><span>多方实时沟通</span></div>
          </div>
        </div>
      </div>

      <!-- 右侧表单 -->
      <div class="login-right">
        <div class="form-wrapper">
          <h2>欢迎登录</h2>
          <p class="subtitle">请输入您的账号信息</p>

          <div class="form-group">
            <van-field v-model="username" label="账号" placeholder="请输入用户名" left-icon="manager-o" clearable size="large" />
            <van-field v-model="password" type="password" label="密码" placeholder="请输入密码" left-icon="lock" clearable size="large" />
          </div>

          <div class="form-actions">
            <van-button type="primary" block round size="large" :loading="loading" @click="onLogin" class="login-btn">
              登 录
            </van-button>
            <div class="form-footer">
              <span>还没有账号？</span>
              <a @click="router.push('/register')">立即注册</a>
            </div>
          </div>

          <div class="demo-accounts">
            <p>演示账号 (密码均为 123456):</p>
            <div class="account-chips">
              <van-tag plain type="danger" size="medium">admin / admin123 管理员</van-tag>
              <van-tag plain type="primary" size="medium">elderly1 老人</van-tag>
              <van-tag plain type="warning" size="medium">family1 家属</van-tag>
              <van-tag plain type="success" size="medium">worker1 服务人员</van-tag>
            </div>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<style scoped>
.login-page {
  height: 100vh;
  display: flex;
  align-items: center;
  justify-content: center;
  background: #f0f2f5;
}
.login-container {
  display: flex;
  width: 960px;
  height: 560px;
  border-radius: 16px;
  overflow: hidden;
  box-shadow: 0 8px 40px rgba(0,0,0,0.12);
}
.login-left {
  flex: 1;
  background: linear-gradient(135deg, #1a1a2e 0%, #16213e 50%, #0f3460 100%);
  display: flex;
  align-items: center;
  justify-content: center;
  padding: 40px;
}
.left-content {
  color: #fff;
  text-align: center;
}
.left-content h1 {
  font-size: 32px;
  font-weight: bold;
  margin: 20px 0 12px;
  line-height: 1.3;
}
.left-content p {
  font-size: 15px;
  opacity: 0.75;
  margin-bottom: 32px;
}
.features {
  display: grid;
  grid-template-columns: 1fr 1fr;
  gap: 12px;
}
.feature-item {
  display: flex;
  align-items: center;
  gap: 8px;
  padding: 10px 14px;
  background: rgba(255,255,255,0.08);
  border-radius: 8px;
  font-size: 14px;
}

.login-right {
  flex: 1;
  background: #fff;
  display: flex;
  align-items: center;
  justify-content: center;
  padding: 40px;
}
.form-wrapper {
  width: 100%;
  max-width: 360px;
}
.form-wrapper h2 {
  font-size: 26px;
  font-weight: 600;
  color: #1a1a2e;
  margin-bottom: 6px;
}
.subtitle {
  font-size: 14px;
  color: #999;
  margin-bottom: 28px;
}
.form-group {
  margin-bottom: 24px;
}
.form-group .van-field {
  border: 1px solid #f0f0f0;
  border-radius: 8px;
  margin-bottom: 16px;
  transition: border-color 0.2s;
}
.form-group .van-field:focus-within {
  border-color: #1890ff;
}
.login-btn {
  font-size: 16px;
  font-weight: 600;
  height: 44px;
}
.form-footer {
  text-align: center;
  margin-top: 16px;
  font-size: 14px;
  color: #999;
}
.form-footer a {
  color: #1890ff;
  cursor: pointer;
  margin-left: 4px;
}
.form-footer a:hover { text-decoration: underline; }

.demo-accounts {
  margin-top: 24px;
  padding-top: 20px;
  border-top: 1px solid #f0f0f0;
}
.demo-accounts p {
  font-size: 12px;
  color: #bbb;
  margin-bottom: 8px;
}
.account-chips {
  display: flex;
  flex-wrap: wrap;
  gap: 6px;
}
</style>
