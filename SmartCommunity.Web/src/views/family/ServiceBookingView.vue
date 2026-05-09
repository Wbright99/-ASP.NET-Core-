<script setup lang="ts">
import { ref, onMounted, watch } from 'vue'
import { useRouter } from 'vue-router'
import { showToast, showLoadingToast } from 'vant'
import { getElderlyByFamily, getServiceItems, createOrder } from '@/api'
import { useUserStore } from '@/store'

const router = useRouter()
const userStore = useUserStore()
const elderlyList = ref<any[]>([])
const services = ref<any[]>([])
const loading = ref(false)
const searchText = ref('')
const selectedElderly = ref<any>(null)
const showElderlyPicker = ref(false)

onMounted(async () => {
  loading.value = true
  try {
    const [elderlyRes, serviceRes] = await Promise.all([
      getElderlyByFamily(userStore.user!.id),
      getServiceItems({ pageSize: 50 }),
    ])
    elderlyList.value = elderlyRes.data || []
    services.value = serviceRes.data?.items || []
    if (elderlyList.value.length === 1) {
      selectedElderly.value = elderlyList.value[0]
    }
  } finally { loading.value = false }
})

const filteredServices = ref<any[]>([])
watch([searchText, services], () => {
  if (!searchText.value) {
    filteredServices.value = services.value
  } else {
    const kw = searchText.value.toLowerCase()
    filteredServices.value = services.value.filter(s =>
      s.name.toLowerCase().includes(kw) || s.category?.includes(kw)
    )
  }
}, { immediate: true })

// 预约弹窗
const showBook = ref(false)
const selectedService = ref<any>(null)
const serviceDate = ref('')
const serviceTime = ref('')
const serviceAddress = ref('')
const remark = ref('')
const showDatePicker = ref(false)
const showTimePicker = ref(false)

const onBook = (item: any) => {
  if (!selectedElderly.value) {
    showToast('请先选择要预约服务的老人')
    return
  }
  selectedService.value = item
  serviceDate.value = ''
  serviceTime.value = ''
  serviceAddress.value = selectedElderly.value.address || ''
  remark.value = ''
  showBook.value = true
}

const minDate = new Date()

const pad = (s: string) => String(s).replace(/\D/g, '').padStart(2, '0')

const onDateConfirm = ({ selectedValues }: any) => {
  serviceDate.value = `${selectedValues[0]}-${pad(selectedValues[1])}-${pad(selectedValues[2])}`
  showDatePicker.value = false
}

const onTimeConfirm = ({ selectedValues }: any) => {
  serviceTime.value = `${pad(selectedValues[0])}:${pad(selectedValues[1])}:00`
  showTimePicker.value = false
}

const onSubmitBook = async () => {
  if (!serviceDate.value || !serviceTime.value) {
    showToast('请选择服务时间')
    return
  }
  if (!serviceAddress.value.trim()) {
    showToast('请输入服务地址')
    return
  }
  const toast = showLoadingToast('预约中...')
  try {
    await createOrder({
      serviceItemId: selectedService.value.id,
      serviceTime: `${serviceDate.value}T${serviceTime.value}`,
      serviceAddress: serviceAddress.value.trim(),
      remark: remark.value.trim(),
      elderlyId: selectedElderly.value.userId || selectedElderly.value.id,
    })
    toast.close()
    showToast({ type: 'success', message: `已为${selectedElderly.value.userName}预约成功！` })
    showBook.value = false
  } catch (e: any) {
    toast.close()
    showToast(e?.message || '预约失败，请稍后重试')
  }
}

const onSelectElderly = (e: any) => {
  selectedElderly.value = e
  showElderlyPicker.value = false
}
</script>

<template>
  <div class="family-booking">
    <!-- 选择老人 -->
    <div class="elderly-selector" @click="showElderlyPicker = elderlyList.length > 1">
      <div class="selector-left">
        <van-icon name="contact" size="20" color="#1890ff" />
        <span v-if="selectedElderly">为 <b>{{ selectedElderly.userName }}</b> 预约服务</span>
        <span v-else-if="elderlyList.length === 0" class="no-elderly">暂未绑定老人</span>
        <span v-else>选择服务对象</span>
      </div>
      <van-icon v-if="elderlyList.length > 1" name="arrow" color="#999" />
    </div>

    <van-search v-model="searchText" placeholder="搜索服务项目" shape="round" />

    <div class="service-grid">
      <div class="service-card" v-for="item in filteredServices" :key="item.id" @click="onBook(item)">
        <div class="service-card-icon">
          <van-icon :name="item.icon || 'gem-o'" size="36" color="#667eea" />
        </div>
        <div class="service-card-body">
          <h3>{{ item.name }}</h3>
          <p class="desc">{{ item.description }}</p>
          <div class="service-card-footer">
            <span class="price">¥{{ item.price }}</span>
            <span class="duration">{{ item.duration }}分钟</span>
            <van-button type="primary" size="mini" round>代预约</van-button>
          </div>
        </div>
      </div>
    </div>

    <van-empty v-if="filteredServices.length === 0 && !loading" description="暂无服务项目" />

    <!-- 老人选择弹窗 -->
    <van-popup v-model:show="showElderlyPicker" round position="bottom" safe-area-inset-bottom>
      <van-picker
        title="选择老人"
        :columns="elderlyList.map(e => ({ text: e.userName, value: e }))"
        @confirm="({ selectedOptions }: any) => onSelectElderly(selectedOptions[0].value)"
        @cancel="showElderlyPicker = false"
      />
    </van-popup>

    <!-- 预约弹窗 -->
    <van-popup v-model:show="showBook" round position="bottom" :style="{ maxHeight: '85vh' }" safe-area-inset-bottom>
      <div class="book-popup">
        <div class="book-popup-header">
          <h3>代预约服务</h3>
          <van-icon name="cross" size="20" @click="showBook = false" class="close-icon" />
        </div>

        <div class="book-elderly-info" v-if="selectedElderly">
          <van-icon name="contact" size="20" color="#1890ff" />
          <span>服务对象：{{ selectedElderly.userName }}</span>
        </div>

        <div class="book-service-info">
          <van-icon :name="selectedService?.icon || 'gem-o'" size="28" color="#667eea" />
          <div>
            <h4>{{ selectedService?.name }}</h4>
            <p>{{ selectedService?.description }}</p>
          </div>
          <span class="book-price">¥{{ selectedService?.price }}</span>
        </div>

        <van-cell-group inset class="book-form">
          <van-field
            :model-value="serviceDate"
            label="服务日期"
            placeholder="请选择日期"
            readonly
            is-link
            @click="showDatePicker = true"
            right-icon="calendar-o"
          />
          <van-field
            :model-value="serviceTime"
            label="服务时间"
            placeholder="请选择时间"
            readonly
            is-link
            @click="showTimePicker = true"
            right-icon="clock-o"
          />
          <van-field
            v-model="serviceAddress"
            label="服务地址"
            placeholder="请输入详细地址"
            clearable
          />
          <van-field
            v-model="remark"
            label="备注"
            type="textarea"
            placeholder="如有特殊需求请在此说明"
            rows="2"
            autosize
          />
        </van-cell-group>

        <div class="book-btns">
          <van-button type="primary" block round size="large" @click="onSubmitBook">
            确认预约
          </van-button>
        </div>
      </div>
    </van-popup>

    <!-- 日期选择器 -->
    <van-popup v-model:show="showDatePicker" round position="bottom" safe-area-inset-bottom>
      <van-date-picker title="选择日期" :min-date="minDate" @confirm="onDateConfirm" @cancel="showDatePicker = false" />
    </van-popup>

    <!-- 时间选择器 -->
    <van-popup v-model:show="showTimePicker" round position="bottom" safe-area-inset-bottom>
      <van-time-picker title="选择时间" @confirm="onTimeConfirm" @cancel="showTimePicker = false" />
    </van-popup>
  </div>
</template>

<style scoped>
.family-booking { padding-bottom: 80px; }

.elderly-selector {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding: 14px 16px;
  background: #fff;
  margin-bottom: 8px;
  cursor: pointer;
}
.selector-left { display: flex; align-items: center; gap: 8px; font-size: 14px; color: #333; }
.selector-left b { color: #1890ff; }
.no-elderly { color: #999; }

.service-grid {
  display: grid;
  grid-template-columns: repeat(auto-fill, minmax(300px, 1fr));
  gap: 16px;
  padding: 16px;
}
.service-card {
  background: #fff;
  border-radius: 12px;
  padding: 20px;
  display: flex;
  gap: 16px;
  cursor: pointer;
  box-shadow: 0 2px 8px rgba(0,0,0,0.04);
  transition: all 0.2s;
  border: 1px solid #f0f0f0;
}
.service-card:hover {
  border-color: #667eea;
  box-shadow: 0 4px 16px rgba(102,126,234,0.15);
  transform: translateY(-2px);
}
.service-card-icon {
  width: 60px;
  height: 60px;
  border-radius: 14px;
  background: #f0edff;
  display: flex;
  align-items: center;
  justify-content: center;
  flex-shrink: 0;
}
.service-card-body { flex: 1; min-width: 0; }
.service-card-body h3 { font-size: 17px; font-weight: 600; margin: 0 0 6px; color: #333; }
.service-card-body .desc { font-size: 13px; color: #999; margin: 0 0 10px; line-height: 1.4; }
.service-card-footer { display: flex; align-items: center; gap: 12px; }
.service-card-footer .price { font-size: 20px; color: #ee0a24; font-weight: bold; }
.service-card-footer .duration { font-size: 13px; color: #bbb; }

/* 预约弹窗 */
.book-popup { padding: 20px; max-height: 85vh; overflow-y: auto; }
.book-popup-header { display: flex; justify-content: space-between; align-items: center; margin-bottom: 16px; }
.book-popup-header h3 { font-size: 20px; font-weight: 600; margin: 0; }
.close-icon { cursor: pointer; color: #999; }

.book-elderly-info {
  display: flex;
  align-items: center;
  gap: 8px;
  padding: 10px 14px;
  background: #e6f7ff;
  border-radius: 8px;
  margin-bottom: 12px;
  font-size: 14px;
  color: #1890ff;
}
.book-elderly-info b { margin: 0 2px; }

.book-service-info {
  display: flex;
  align-items: center;
  gap: 12px;
  padding: 16px;
  background: #f5f7fa;
  border-radius: 10px;
  margin-bottom: 20px;
}
.book-service-info h4 { font-size: 16px; margin: 0 0 4px; }
.book-service-info p { font-size: 13px; color: #999; margin: 0; }
.book-price { font-size: 22px; color: #ee0a24; font-weight: bold; margin-left: auto; }

.book-form { margin-bottom: 20px; }
.book-btns { padding: 8px 0; }
</style>
