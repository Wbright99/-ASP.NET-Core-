import request from '@/utils/request'

// ========== 认证 ==========
export const login = (data: any) => request.post('/auth/login', data)
export const register = (data: any) => request.post('/auth/register', data)

// ========== 用户 ==========
export const getMe = () => request.get('/user/me')
export const updateUser = (id: number, data: any) => request.put(`/user/${id}`, data)
export const changePassword = (data: any) => request.post('/user/change-password', data)
export const resetPassword = (id: number, data: any) => request.post(`/user/${id}/reset-password`, data)
export const deleteUser = (id: number) => request.delete(`/user/${id}`)
export const toggleUserActive = (id: number) => request.post(`/user/${id}/toggle`)

// ========== 老人档案 ==========
export const getElderlyById = (id: number) => request.get(`/elderly/${id}`)
export const getElderlyByUserId = (userId: number) => request.get(`/elderly/user/${userId}`)
export const getAllElderly = () => request.get('/elderly')
export const createElderly = (data: any) => request.post('/elderly', data)
export const updateElderly = (id: number, data: any) => request.put(`/elderly/${id}`, data)
export const addFamilyRelation = (data: any) => request.post('/elderly/family-relation', data)
export const getFamilyRelations = (elderlyUserId: number) => request.get(`/elderly/${elderlyUserId}/family`)
export const getElderlyByFamily = (familyUserId: number) => request.get(`/elderly/family/${familyUserId}`)
export const generateInviteCode = (elderlyUserId: number) => request.post(`/elderly/invite-code/${elderlyUserId}`)
export const bindByInviteCode = (data: any) => request.post('/elderly/bind-by-code', data)

// ========== 健康数据 ==========
export const uploadHealthData = (data: any) => request.post('/health', data)
export const getHealthData = (elderlyId: number, params?: any) => request.get(`/health/elderly/${elderlyId}`, { params })
export const getHealthStats = (elderlyId: number, days = 7) => request.get(`/health/stats/${elderlyId}`, { params: { days } })
export const getLatestHealth = (elderlyId: number) => request.get(`/health/latest/${elderlyId}`)

// ========== 服务项目 ==========
export const getServiceItems = (params?: any) => request.get('/serviceitem', { params })
export const getServiceItemById = (id: number) => request.get(`/serviceitem/${id}`)

// ========== 订单 ==========
export const createOrder = (data: any) => request.post('/order', data)
export const getOrderById = (id: number) => request.get(`/order/${id}`)
export const getMyOrders = () => request.get('/order/my')
export const getBookedByMe = () => request.get('/order/booked-by-me')
export const getElderlyOrders = () => request.get('/order/elderly')
export const getWorkerOrders = () => request.get('/order/worker')
export const getAvailableOrders = () => request.get('/order/available')
export const getOrdersPaged = (params?: any) => request.get('/order', { params })
export const assignOrder = (id: number, data: any) => request.post(`/order/${id}/assign`, data)
export const acceptOrder = (id: number) => request.post(`/order/${id}/accept`)
export const checkInOrder = (id: number) => request.post(`/order/${id}/check-in`)
export const checkOutOrder = (id: number) => request.post(`/order/${id}/check-out`)
export const completeOrder = (id: number, data: any) => request.post(`/order/${id}/complete`, data)
export const cancelOrder = (id: number) => request.post(`/order/${id}/cancel`)
export const rateOrder = (id: number, data: any) => request.post(`/order/${id}/rate`, data)
export const payOrder = (id: number) => request.post(`/order/${id}/pay`)

// ========== 告警 ==========
export const createAlarm = (data: any) => request.post('/alarm', data)
export const sosAlarm = (data?: any) => request.post('/alarm/sos', data)
export const getUnhandledAlarms = () => request.get('/alarm/unhandled')
export const getMyAlarms = () => request.get('/alarm/my')
export const handleAlarm = (id: number, data: any) => request.post(`/alarm/${id}/handle`, data)
export const getAlarmsPaged = (params?: any) => request.get('/alarm', { params })

// ========== 安全区域 ==========
export const createSafetyZone = (data: any) => request.post('/safetyzone', data)
export const getSafetyZones = (elderlyId: number) => request.get(`/safetyzone/elderly/${elderlyId}`)
export const toggleSafetyZone = (id: number) => request.post(`/safetyzone/${id}/toggle`)
export const deleteSafetyZone = (id: number) => request.delete(`/safetyzone/${id}`)

// ========== 统计 ==========
export const getDashboard = () => request.get('/stats/dashboard')
export const getOrderStats = (days = 30) => request.get('/stats/orders', { params: { days } })
export const getWorkerIncome = () => request.get('/stats/worker-income')
export const getMyWorkRecords = () => request.get('/workrecord/my')

// ========== 聊天 ==========
export const sendMessage = (data: any) => request.post('/chat/send', data)
export const getMessages = (contactId: number, params?: any) => request.get(`/chat/messages/${contactId}`, { params })
export const getConversations = () => request.get('/chat/conversations')
export const getContacts = () => request.get('/chat/contacts')
export const markChatRead = (contactId: number) => request.post(`/chat/read/${contactId}`)
export const getUnreadCount = () => request.get('/chat/unread')
