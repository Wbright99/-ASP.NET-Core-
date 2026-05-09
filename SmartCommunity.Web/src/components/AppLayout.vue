<script setup lang="ts">
import { ref, computed, onMounted, onUnmounted } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { useUserStore } from '@/store'
import { getUnreadCount } from '@/api'

const route = useRoute()
const router = useRouter()
const userStore = useUserStore()
const collapsed = ref(false)
const unreadCount = ref(0)

// 角色名称
const roleName = computed(() => {
  switch (userStore.user?.role) {
    case 1: return '管理员'
    case 2: return '老人'
    case 3: return '家属'
    case 4: return '服务人员'
    default: return ''
  }
})

// 菜单配置
const menuItems = computed(() => {
  const role = userStore.user?.role
  if (role === 2) return [
    { icon: 'home-o', text: '首页', path: '/elderly/home' },
    { icon: 'apps-o', text: '服务超市', path: '/elderly/services' },
    { icon: 'like-o', text: '健康数据', path: '/elderly/health' },
    { icon: 'orders-o', text: '我的订单', path: '/elderly/orders' },
    { icon: 'chat-o', text: '消息中心', path: '/elderly/chat' },
    { icon: 'user-o', text: '个人中心', path: '/elderly/profile' },
  ]
  if (role === 3) return [
    { icon: 'home-o', text: '首页', path: '/family/home' },
    { icon: 'orders-o', text: '订单管理', path: '/family/orders' },
    { icon: 'chat-o', text: '消息中心', path: '/family/chat' },
    { icon: 'user-o', text: '个人中心', path: '/family/profile' },
  ]
  if (role === 4) return [
    { icon: 'todo-list-o', text: '工单中心', path: '/worker/home' },
    { icon: 'records', text: '工作记录', path: '/worker/records' },
    { icon: 'chat-o', text: '消息中心', path: '/worker/chat' },
    { icon: 'user-o', text: '个人中心', path: '/worker/profile' },
  ]
  if (role === 1) return [
    { icon: 'chart-trending-o', text: '数据看板', path: '/admin/home' },
    { icon: 'friends-o', text: '用户管理', path: '/admin/users' },
    { icon: 'orders-o', text: '工单管理', path: '/admin/orders' },
    { icon: 'gift-o', text: '服务管理', path: '/admin/services' },
    { icon: 'bell', text: '告警管理', path: '/admin/alarms' },
    { icon: 'chat-o', text: '消息中心', path: '/admin/chat' },
    { icon: 'user-o', text: '个人中心', path: '/admin/profile' },
  ]
  return []
})

const pageTitle = computed(() => route.meta.title as string || '智慧社区助老服务系统')

const onMenuClick = (path: string) => {
  router.push(path)
}

const onLogout = () => {
  userStore.logout()
  router.push('/login')
}

// 定时刷新未读数
const pollUnread = async () => {
  try {
    const res = await getUnreadCount()
    unreadCount.value = res.data
  } catch { /* */ }
}

let unreadTimer: ReturnType<typeof setInterval>
onMounted(() => {
  pollUnread()
  unreadTimer = setInterval(pollUnread, 15000)
})
onUnmounted(() => {
  clearInterval(unreadTimer)
})
</script>

<template>
  <div class="app-layout">
    <!-- 侧边栏 -->
    <aside class="sidebar" :class="{ collapsed }">
      <div class="logo-area">
        <van-icon name="wap-home" size="28" color="#fff" />
        <span v-show="!collapsed" class="logo-text">智慧助老</span>
      </div>

      <nav class="menu-list">
        <div
          v-for="item in menuItems"
          :key="item.path"
          class="menu-item"
          :class="{ active: route.path === item.path || (item.path !== '/' && route.path.startsWith(item.path) && route.meta.tab) }"
          @click="onMenuClick(item.path)"
        >
          <van-badge :content="item.text === '消息中心' && unreadCount > 0 ? unreadCount : undefined" :max="99">
            <van-icon :name="item.icon" size="22" />
          </van-badge>
          <span v-show="!collapsed" class="menu-text">{{ item.text }}</span>
        </div>
      </nav>

      <!-- 底部用户信息 -->
      <div class="sidebar-footer">
        <div class="user-info" v-show="!collapsed">
          <van-icon name="manager" size="36" color="#a0c4ff" />
          <div class="user-detail">
            <span class="name">{{ userStore.user?.realName }}</span>
            <span class="role">{{ roleName }}</span>
          </div>
        </div>
        <div class="footer-actions">
          <van-icon name="setting-o" size="20" class="action-icon" title="设置" />
          <van-icon name="power-off" size="20" class="action-icon logout" title="退出" @click="onLogout" />
        </div>
      </div>
    </aside>

    <!-- 主内容区 -->
    <main class="main-content">
      <!-- 顶部栏 -->
      <header class="top-bar">
        <div class="top-left">
          <van-icon
            :name="collapsed ? 'arrow' : 'arrow-left'"
            size="20"
            class="toggle-btn"
            @click="collapsed = !collapsed"
          />
          <h2 class="page-title">{{ pageTitle }}</h2>
        </div>
        <div class="top-right">
          <van-badge :content="unreadCount > 0 ? unreadCount : undefined" :max="99">
            <van-icon name="bell" size="22" class="top-icon" @click="router.push(menuItems.find(m => m.text === '消息中心')?.path || '/')" />
          </van-badge>
          <van-dropdown-menu class="user-dropdown">
            <van-dropdown-item :title="userStore.user?.realName">
              <van-cell title="修改密码" is-link />
              <van-cell title="退出登录" is-link @click="onLogout" />
            </van-dropdown-item>
          </van-dropdown-menu>
        </div>
      </header>

      <!-- 内容区 -->
      <div class="content-wrapper">
        <router-view />
      </div>
    </main>
  </div>
</template>

<style scoped>
.app-layout {
  display: flex;
  height: 100vh;
  background: #f0f2f5;
}

/* ===== 侧边栏 ===== */
.sidebar {
  width: 220px;
  background: linear-gradient(180deg, #1a1a2e 0%, #16213e 100%);
  display: flex;
  flex-direction: column;
  transition: width 0.3s ease;
  flex-shrink: 0;
  overflow: hidden;
}
.sidebar.collapsed {
  width: 64px;
}

.logo-area {
  display: flex;
  align-items: center;
  gap: 10px;
  padding: 20px 16px;
  border-bottom: 1px solid rgba(255,255,255,0.08);
}
.logo-text {
  color: #fff;
  font-size: 18px;
  font-weight: bold;
  white-space: nowrap;
}

.menu-list {
  flex: 1;
  padding: 12px 8px;
  overflow-y: auto;
}
.menu-item {
  display: flex;
  align-items: center;
  gap: 12px;
  padding: 12px 14px;
  border-radius: 8px;
  color: rgba(255,255,255,0.65);
  cursor: pointer;
  margin-bottom: 4px;
  transition: all 0.2s;
  white-space: nowrap;
}
.menu-item:hover {
  background: rgba(255,255,255,0.08);
  color: #fff;
}
.menu-item.active {
  background: #1890ff;
  color: #fff;
  box-shadow: 0 2px 8px rgba(24,144,255,0.3);
}
.menu-text {
  font-size: 15px;
}

.sidebar-footer {
  padding: 16px;
  border-top: 1px solid rgba(255,255,255,0.08);
}
.user-info {
  display: flex;
  align-items: center;
  gap: 10px;
  margin-bottom: 12px;
}
.user-detail {
  display: flex;
  flex-direction: column;
}
.user-detail .name {
  color: #fff;
  font-size: 14px;
  font-weight: 500;
}
.user-detail .role {
  color: rgba(255,255,255,0.5);
  font-size: 12px;
}
.footer-actions {
  display: flex;
  gap: 16px;
  justify-content: center;
}
.action-icon {
  color: rgba(255,255,255,0.5);
  cursor: pointer;
  padding: 6px;
  border-radius: 6px;
  transition: all 0.2s;
}
.action-icon:hover {
  color: #fff;
  background: rgba(255,255,255,0.1);
}
.action-icon.logout:hover {
  color: #ff4d4f;
  background: rgba(255,77,79,0.15);
}

/* ===== 主内容区 ===== */
.main-content {
  flex: 1;
  display: flex;
  flex-direction: column;
  overflow: hidden;
}

.top-bar {
  height: 56px;
  background: #fff;
  display: flex;
  align-items: center;
  justify-content: space-between;
  padding: 0 24px;
  box-shadow: 0 1px 4px rgba(0,0,0,0.08);
  flex-shrink: 0;
}
.top-left {
  display: flex;
  align-items: center;
  gap: 16px;
}
.toggle-btn {
  cursor: pointer;
  color: #666;
  padding: 4px;
  border-radius: 4px;
  transition: all 0.2s;
}
.toggle-btn:hover {
  background: #f0f0f0;
  color: #1890ff;
}
.page-title {
  font-size: 18px;
  font-weight: 600;
  color: #1a1a2e;
  margin: 0;
}
.top-right {
  display: flex;
  align-items: center;
  gap: 20px;
}
.top-icon {
  cursor: pointer;
  color: #666;
  transition: color 0.2s;
}
.top-icon:hover {
  color: #1890ff;
}
.user-dropdown {
  background: transparent;
}
:deep(.van-dropdown-menu__bar) {
  box-shadow: none;
  background: transparent;
}

.content-wrapper {
  flex: 1;
  overflow-y: auto;
  padding: 20px;
}
</style>
