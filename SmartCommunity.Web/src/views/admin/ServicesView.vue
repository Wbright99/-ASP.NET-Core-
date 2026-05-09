<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { showToast, showLoadingToast } from 'vant'
import { getServiceItems } from '@/api'
import request from '@/utils/request'

const services = ref<any[]>([])
const loading = ref(false)

onMounted(loadServices)

async function loadServices() {
  loading.value = true
  try {
    const res = await getServiceItems({ pageSize: 50 })
    services.value = res.data.items
  } finally { loading.value = false }
}

const onToggle = async (item: any) => {
  const toast = showLoadingToast('操作中...')
  try {
    await request.post(`/serviceitem/${item.id}/toggle`)
    toast.close()
    showToast({ type: 'success', message: item.isActive ? '已下架' : '已上架' })
    item.isActive = !item.isActive
  } catch { toast.close() }
}

// 新增服务
const showCreate = ref(false)
const createForm = ref({
  name: '',
  description: '',
  category: '',
  price: 0,
  duration: 60,
  icon: 'gem-o',
})
const createLoading = ref(false)

const onCreateService = () => {
  createForm.value = { name: '', description: '', category: '', price: 0, duration: 60, icon: 'gem-o' }
  showCreate.value = true
}

const onSubmitCreate = async () => {
  if (!createForm.value.name.trim()) { showToast('请输入服务名称'); return }
  if (createForm.value.price <= 0) { showToast('请输入有效价格'); return }
  createLoading.value = true
  const toast = showLoadingToast('创建中...')
  try {
    await request.post('/serviceitem', createForm.value)
    toast.close()
    showToast({ type: 'success', message: '创建成功' })
    showCreate.value = false
    loadServices()
  } catch { toast.close() }
  finally { createLoading.value = false }
}
</script>

<template>
  <div class="services-page">
    <div class="page-card">
      <div class="card-header">
        <div>
          <h3>服务管理</h3>
          <p>管理系统中所有服务项目，点击开关控制上下架</p>
        </div>
        <van-button type="primary" size="small" round @click="onCreateService">
          <van-icon name="plus" /> 新增服务
        </van-button>
      </div>

      <div class="service-grid">
        <div class="service-item" v-for="s in services" :key="s.id" :class="{ inactive: !s.isActive }">
          <div class="service-icon" :style="{ background: s.isActive ? '#e6f7ff' : '#f5f5f5' }">
            <van-icon :name="s.icon || 'gem-o'" size="32" :color="s.isActive ? '#1890ff' : '#999'" />
          </div>
          <div class="service-info">
            <div class="service-name-row">
              <h4>{{ s.name }}</h4>
              <van-tag :type="s.isActive ? 'success' : 'default'" plain>{{ s.isActive ? '已上架' : '已下架' }}</van-tag>
            </div>
            <p class="desc">{{ s.description }}</p>
            <p class="category">分类: {{ s.category || '未分类' }}</p>
            <div class="service-meta">
              <span class="price">¥{{ s.price }}</span>
              <span class="duration">{{ s.duration }}分钟</span>
            </div>
          </div>
          <div class="service-action">
            <van-switch :model-value="s.isActive" size="24" @update:model-value="onToggle(s)" />
            <span class="toggle-label">{{ s.isActive ? '上架中' : '已下架' }}</span>
          </div>
        </div>
      </div>

      <van-empty v-if="services.length === 0 && !loading" description="暂无服务项目" />
    </div>

    <!-- 新增服务弹窗 -->
    <van-popup v-model:show="showCreate" round position="bottom" :style="{ maxHeight: '85vh' }" safe-area-inset-bottom>
      <div class="create-popup">
        <div class="create-popup-header">
          <h3>新增服务项目</h3>
          <van-icon name="cross" size="20" @click="showCreate = false" />
        </div>
        <van-cell-group inset>
          <van-field v-model="createForm.name" label="名称" placeholder="请输入服务名称" clearable />
          <van-field v-model="createForm.description" label="描述" type="textarea" placeholder="请输入服务描述" rows="2" autosize />
          <van-field v-model="createForm.category" label="分类" placeholder="如：照料、健康、医疗" clearable />
          <van-field v-model="createForm.price" label="价格" type="number" placeholder="请输入价格" />
          <van-field v-model="createForm.duration" label="时长(分钟)" type="number" placeholder="预计服务时长" />
        </van-cell-group>
        <div class="create-btns">
          <van-button type="primary" block round size="large" :loading="createLoading" @click="onSubmitCreate">
            确认创建
          </van-button>
        </div>
      </div>
    </van-popup>
  </div>
</template>

<style scoped>
.services-page { }
.page-card {
  background: #fff;
  border-radius: 12px;
  padding: 24px;
  box-shadow: 0 2px 12px rgba(0,0,0,0.06);
}
.card-header { margin-bottom: 20px; display: flex; justify-content: space-between; align-items: flex-start; }
.card-header h3 { font-size: 20px; font-weight: 600; color: #1a1a2e; margin: 0 0 6px; }
.card-header p { font-size: 14px; color: #999; margin: 0; }

.service-grid {
  display: grid;
  grid-template-columns: repeat(auto-fill, minmax(360px, 1fr));
  gap: 16px;
}
.service-item {
  display: flex;
  gap: 16px;
  padding: 20px;
  border: 1px solid #f0f0f0;
  border-radius: 12px;
  transition: all 0.2s;
  align-items: flex-start;
}
.service-item:hover { border-color: #1890ff; box-shadow: 0 2px 8px rgba(24,144,255,0.15); }
.service-item.inactive { opacity: 0.7; }
.service-icon {
  width: 56px;
  height: 56px;
  border-radius: 12px;
  display: flex;
  align-items: center;
  justify-content: center;
  flex-shrink: 0;
}
.service-info { flex: 1; min-width: 0; }
.service-name-row { display: flex; align-items: center; gap: 8px; margin-bottom: 6px; }
.service-name-row h4 { font-size: 16px; font-weight: 600; margin: 0; color: #333; }
.desc { font-size: 13px; color: #999; margin: 0 0 4px; }
.category { font-size: 12px; color: #bbb; margin: 0 0 8px; }
.service-meta { display: flex; align-items: center; gap: 16px; }
.service-meta .price { font-size: 18px; font-weight: bold; color: #ee0a24; }
.service-meta .duration { font-size: 13px; color: #999; }
.service-action { display: flex; flex-direction: column; align-items: center; gap: 6px; flex-shrink: 0; }
.toggle-label { font-size: 12px; color: #999; }

.create-popup { padding: 24px; max-height: 85vh; overflow-y: auto; }
.create-popup-header { display: flex; justify-content: space-between; align-items: center; margin-bottom: 20px; }
.create-popup-header h3 { font-size: 20px; font-weight: 600; margin: 0; }
.create-btns { padding: 20px 0; }
</style>
