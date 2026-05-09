import { createRouter, createWebHistory, type RouteRecordRaw } from 'vue-router'
import { useUserStore } from '@/store'

const routes: RouteRecordRaw[] = [
  {
    path: '/login',
    name: 'Login',
    component: () => import('@/views/auth/LoginView.vue'),
    meta: { title: '登录' },
  },
  {
    path: '/register',
    name: 'Register',
    component: () => import('@/views/auth/RegisterView.vue'),
    meta: { title: '注册' },
  },
  // 老人端
  {
    path: '/elderly',
    component: () => import('@/components/AppLayout.vue'),
    meta: { role: 2 },
    children: [
      { path: '', redirect: '/elderly/home' },
      { path: 'home', name: 'ElderlyHome', component: () => import('@/views/elderly/HomeView.vue'), meta: { title: '首页' } },
      { path: 'services', name: 'ElderlyServices', component: () => import('@/views/elderly/ServiceListView.vue'), meta: { title: '服务超市' } },
      { path: 'health', name: 'ElderlyHealth', component: () => import('@/views/elderly/HealthView.vue'), meta: { title: '健康数据' } },
      { path: 'orders', name: 'ElderlyOrders', component: () => import('@/views/elderly/MyOrdersView.vue'), meta: { title: '我的订单' } },
      { path: 'chat', name: 'ElderlyChat', component: () => import('@/views/chat/ChatView.vue'), meta: { title: '消息中心' } },
      { path: 'profile', name: 'ElderlyProfile', component: () => import('@/views/elderly/ProfileView.vue'), meta: { title: '个人中心' } },
    ],
  },
  // 家属端
  {
    path: '/family',
    component: () => import('@/components/AppLayout.vue'),
    meta: { role: 3 },
    children: [
      { path: '', redirect: '/family/home' },
      { path: 'home', name: 'FamilyHome', component: () => import('@/views/family/HomeView.vue'), meta: { title: '首页' } },
      { path: 'booking', name: 'FamilyBooking', component: () => import('@/views/family/ServiceBookingView.vue'), meta: { title: '代预约服务' } },
      { path: 'health/:elderlyId', name: 'FamilyHealth', component: () => import('@/views/family/ElderlyHealthView.vue'), meta: { title: '健康数据' } },
      { path: 'zones/:elderlyId', name: 'FamilyZones', component: () => import('@/views/family/SafetyZoneView.vue'), meta: { title: '安全区域' } },
      { path: 'orders', name: 'FamilyOrders', component: () => import('@/views/family/OrderView.vue'), meta: { title: '订单管理' } },
      { path: 'chat', name: 'FamilyChat', component: () => import('@/views/chat/ChatView.vue'), meta: { title: '消息中心' } },
      { path: 'profile', name: 'FamilyProfile', component: () => import('@/views/family/ProfileView.vue'), meta: { title: '个人中心' } },
    ],
  },
  // 服务端
  {
    path: '/worker',
    component: () => import('@/components/AppLayout.vue'),
    meta: { role: 4 },
    children: [
      { path: '', redirect: '/worker/home' },
      { path: 'home', name: 'WorkerHome', component: () => import('@/views/worker/HomeView.vue'), meta: { title: '工单中心' } },
      { path: 'order/:id', name: 'WorkerOrderDetail', component: () => import('@/views/worker/OrderDetailView.vue'), meta: { title: '工单详情' } },
      { path: 'records', name: 'WorkerRecords', component: () => import('@/views/worker/RecordsView.vue'), meta: { title: '工作记录' } },
      { path: 'chat', name: 'WorkerChat', component: () => import('@/views/chat/ChatView.vue'), meta: { title: '消息中心' } },
      { path: 'profile', name: 'WorkerProfile', component: () => import('@/views/worker/ProfileView.vue'), meta: { title: '个人中心' } },
    ],
  },
  // 管理端
  {
    path: '/admin',
    component: () => import('@/components/AppLayout.vue'),
    meta: { role: 1 },
    children: [
      { path: '', redirect: '/admin/home' },
      { path: 'home', name: 'AdminHome', component: () => import('@/views/admin/HomeView.vue'), meta: { title: '数据看板' } },
      { path: 'users', name: 'AdminUsers', component: () => import('@/views/admin/UsersView.vue'), meta: { title: '用户管理' } },
      { path: 'orders', name: 'AdminOrders', component: () => import('@/views/admin/OrdersView.vue'), meta: { title: '工单管理' } },
      { path: 'services', name: 'AdminServices', component: () => import('@/views/admin/ServicesView.vue'), meta: { title: '服务管理' } },
      { path: 'alarms', name: 'AdminAlarms', component: () => import('@/views/admin/AlarmsView.vue'), meta: { title: '告警管理' } },
      { path: 'chat', name: 'AdminChat', component: () => import('@/views/chat/ChatView.vue'), meta: { title: '消息中心' } },
      { path: 'profile', name: 'AdminProfile', component: () => import('@/views/admin/ProfileView.vue'), meta: { title: '个人中心' } },
    ],
  },
  {
    path: '/',
    redirect: '/login',
  },
]

const router = createRouter({
  history: createWebHistory(),
  routes,
})

router.beforeEach((to, _from, next) => {
  const userStore = useUserStore()

  if (to.path === '/login' || to.path === '/register') {
    if (userStore.isLoggedIn) {
      next(getRolePath(userStore.user?.role))
    } else {
      next()
    }
    return
  }

  if (!userStore.isLoggedIn) {
    next('/login')
    return
  }

  // 角色权限检查：路由meta.role必须与用户角色匹配
  const requiredRole = to.matched.find(r => r.meta.role)?.meta.role as number | undefined
  if (requiredRole && userStore.user?.role !== requiredRole) {
    next(getRolePath(userStore.user?.role))
    return
  }

  next()
})

function getRolePath(role?: number): string {
  switch (role) {
    case 1: return '/admin/home'
    case 2: return '/elderly/home'
    case 3: return '/family/home'
    case 4: return '/worker/home'
    default: return '/login'
  }
}

export default router
