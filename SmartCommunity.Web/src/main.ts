import { createApp } from 'vue'
import { createPinia } from 'pinia'
import { Lazyload } from 'vant'
import router from './router'
import App from './App.vue'

// Vant样式 - 程序化调用的组件样式需手动导入
import 'vant/lib/index.css'
import 'vant/es/toast/style'
import 'vant/es/notify/style'
import 'vant/es/dialog/style'
import 'vant/es/image-preview/style'
// 全局样式
import './assets/styles/global.css'

const app = createApp(App)
app.use(createPinia())
app.use(router)
app.use(Lazyload)
app.mount('#app')
