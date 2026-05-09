import axios from 'axios'
import { showToast } from 'vant'
import router from '@/router'

const request = axios.create({
  baseURL: '/api',
  timeout: 15000,
})

// 请求拦截：自动携带token
request.interceptors.request.use(
  (config) => {
    const token = localStorage.getItem('token')
    if (token) {
      config.headers.Authorization = `Bearer ${token}`
    }
    return config
  },
  (error) => Promise.reject(error)
)

// 响应拦截：统一错误处理
request.interceptors.response.use(
  (response) => {
    const { data } = response
    if (data.code !== 200) {
      const msg = data.msg || '请求失败'
      showToast(msg)
      if (data.code === 401) {
        localStorage.removeItem('token')
        localStorage.removeItem('user')
        router.push('/login')
      }
      return Promise.reject(new Error(msg))
    }
    return data
  },
  (error) => {
    const status = error.response?.status
    const data = error.response?.data
    let msg = ''

    if (data) {
      // 尝试从响应体中获取消息
      msg = data.msg || data.title || data.message || ''
    }

    if (!msg) {
      if (status === 400) msg = '请求参数错误'
      else if (status === 401) msg = '登录已过期，请重新登录'
      else if (status === 403) msg = '没有操作权限'
      else if (status === 404) msg = '请求的资源不存在'
      else if (status === 500) msg = '服务器内部错误'
      else if (error.code === 'ECONNABORTED') msg = '请求超时，请检查网络'
      else if (error.message === 'Network Error') msg = '网络连接失败，请检查网络'
      else msg = '操作失败，请稍后重试'
    }

    showToast(msg)

    if (status === 401) {
      localStorage.removeItem('token')
      localStorage.removeItem('user')
      router.push('/login')
    }

    return Promise.reject(new Error(msg))
  }
)

export default request
