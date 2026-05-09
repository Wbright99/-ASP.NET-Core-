<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { useUserStore } from '@/store'
import { showToast, showLoadingToast } from 'vant'
import { getHealthData, getHealthStats, uploadHealthData, getElderlyByUserId } from '@/api'

const userStore = useUserStore()
const healthList = ref<any[]>([])
const stats = ref<any[]>([])
const activeTab = ref(0)
const loading = ref(false)
const elderlyId = ref(0)

// 上传弹窗
const showUpload = ref(false)
const uploadForm = ref({
  heartRate: '',
  bloodPressureHigh: '',
  bloodPressureLow: '',
  bloodSugar: '',
  bodyTemperature: '',
  bloodOxygen: '',
})

onMounted(loadData)

async function loadData() {
  loading.value = true
  try {
    const elderlyRes = await getElderlyByUserId(userStore.user!.id)
    elderlyId.value = elderlyRes.data.id
    const [dataRes, statsRes] = await Promise.all([
      getHealthData(elderlyId.value, {}),
      getHealthStats(elderlyId.value, 7),
    ])
    healthList.value = dataRes.data
    stats.value = statsRes.data
  } catch { /* */ }
  finally { loading.value = false }
}

const onUpload = async () => {
  const toast = showLoadingToast('上传中...')
  try {
    await uploadHealthData({
      elderlyId: elderlyId.value,
      heartRate: Number(uploadForm.value.heartRate) || null,
      bloodPressureHigh: Number(uploadForm.value.bloodPressureHigh) || null,
      bloodPressureLow: Number(uploadForm.value.bloodPressureLow) || null,
      bloodSugar: Number(uploadForm.value.bloodSugar) || null,
      bodyTemperature: Number(uploadForm.value.bodyTemperature) || null,
      bloodOxygen: Number(uploadForm.value.bloodOxygen) || null,
    })
    toast.close()
    showToast({ type: 'success', message: '健康数据已上传' })
    showUpload.value = false
    uploadForm.value = { heartRate: '', bloodPressureHigh: '', bloodPressureLow: '', bloodSugar: '', bodyTemperature: '', bloodOxygen: '' }
    loadData()
  } catch {
    toast.close()
    showToast('上传失败')
  }
}
</script>

<template>
  <div class="health-page">
    <van-tabs v-model:active="activeTab">
      <van-tab title="最新数据">
        <div class="health-card" v-if="healthList.length > 0">
          <div class="health-header">
            <h3>最新健康数据</h3>
            <span class="health-time">{{ healthList[0]?.recordTime ? new Date(healthList[0].recordTime).toLocaleString() : '' }}</span>
          </div>
          <div class="health-grid">
            <div class="health-item heart">
              <van-icon name="like" size="28" />
              <span class="value">{{ healthList[0]?.heartRate || '--' }}</span>
              <span class="label">心率 bpm</span>
            </div>
            <div class="health-item bp">
              <van-icon name="umbrella-circle" size="28" />
              <span class="value">{{ healthList[0]?.bloodPressureHigh || '--' }}/{{ healthList[0]?.bloodPressureLow || '--' }}</span>
              <span class="label">血压 mmHg</span>
            </div>
            <div class="health-item sugar">
              <van-icon name="smile" size="28" />
              <span class="value">{{ healthList[0]?.bloodSugar || '--' }}</span>
              <span class="label">血糖 mmol/L</span>
            </div>
            <div class="health-item temp">
              <van-icon name="fire" size="28" />
              <span class="value">{{ healthList[0]?.bodyTemperature || '--' }}</span>
              <span class="label">体温 ℃</span>
            </div>
            <div class="health-item oxygen">
              <van-icon name="stop-circle" size="28" />
              <span class="value">{{ healthList[0]?.bloodOxygen || '--' }}%</span>
              <span class="label">血氧</span>
            </div>
          </div>
        </div>
        <van-empty v-else description="暂无健康数据" image-size="80">
          <van-button type="primary" plain round size="small" @click="showUpload = true">上传健康数据</van-button>
        </van-empty>

        <!-- 上传按钮 -->
        <div style="padding:16px" v-if="healthList.length > 0">
          <van-button type="primary" block round @click="showUpload = true">
            <van-icon name="add" /> 上传新数据
          </van-button>
        </div>

        <!-- 历史记录 -->
        <div class="health-card" v-if="healthList.length > 1">
          <h3 style="margin-bottom:12px">历史记录</h3>
          <van-cell v-for="item in healthList.slice(1, 10)" :key="item.id"
            :title="`心率 ${item.heartRate || '--'} | 血压 ${item.bloodPressureHigh || '--'}/${item.bloodPressureLow || '--'}`"
            :label="item.recordTime ? new Date(item.recordTime).toLocaleString() : ''"
            icon="notes-o" />
        </div>
      </van-tab>
      <van-tab title="趋势统计">
        <div class="health-card" v-if="stats.length > 0">
          <h3 style="margin-bottom:16px">近7天趋势</h3>
          <div class="stat-row" v-for="s in stats" :key="s.date">
            <span class="date">{{ s.date.slice(5) }}</span>
            <div class="stat-data">
              <span>心率 <b>{{ s.avgHeartRate?.toFixed(0) || '--' }}</b></span>
              <span>血压 <b>{{ s.avgBloodPressureHigh?.toFixed(0) || '--' }}/{{ s.avgBloodPressureLow?.toFixed(0) || '--' }}</b></span>
              <span>血糖 <b>{{ s.avgBloodSugar?.toFixed(1) || '--' }}</b></span>
            </div>
          </div>
        </div>
        <van-empty v-else description="暂无统计数据" image-size="80" />
      </van-tab>
    </van-tabs>

    <!-- 上传弹窗 -->
    <van-popup v-model:show="showUpload" round position="bottom" :style="{ maxHeight: '85vh' }" safe-area-inset-bottom>
      <div class="upload-popup">
        <div class="upload-header">
          <h3>上传健康数据</h3>
          <van-icon name="cross" size="20" @click="showUpload = false" />
        </div>
        <van-cell-group inset>
          <van-field v-model="uploadForm.heartRate" label="心率" type="number" placeholder="bpm" right-icon="like-o" />
          <van-field v-model="uploadForm.bloodPressureHigh" label="收缩压" type="number" placeholder="mmHg" right-icon="umbrella-circle" />
          <van-field v-model="uploadForm.bloodPressureLow" label="舒张压" type="number" placeholder="mmHg" />
          <van-field v-model="uploadForm.bloodSugar" label="血糖" type="number" placeholder="mmol/L" right-icon="smile-o" />
          <van-field v-model="uploadForm.bodyTemperature" label="体温" type="number" placeholder="℃" right-icon="fire-o" />
          <van-field v-model="uploadForm.bloodOxygen" label="血氧" type="number" placeholder="%" right-icon="stop-circle-o" />
        </van-cell-group>
        <div style="padding:16px">
          <van-button type="primary" block round size="large" @click="onUpload">确认上传</van-button>
        </div>
      </div>
    </van-popup>
  </div>
</template>

<style scoped>
.health-page { padding-bottom: 80px; }

.health-card {
  background: #fff;
  border-radius: 12px;
  padding: 20px;
  margin: 12px 0;
  box-shadow: 0 2px 8px rgba(0,0,0,0.04);
}
.health-header { display: flex; justify-content: space-between; align-items: center; margin-bottom: 16px; }
.health-header h3 { font-size: 17px; font-weight: 600; margin: 0; color: #333; }
.health-time { font-size: 12px; color: #999; }

.health-grid { display: grid; grid-template-columns: repeat(2, 1fr); gap: 12px; }
.health-item {
  background: #f7f8fa; border-radius: 12px; padding: 16px;
  text-align: center; display: flex; flex-direction: column; align-items: center; gap: 6px;
}
.health-item .value { font-size: 26px; font-weight: bold; }
.health-item .label { font-size: 13px; color: #999; }
.heart .value { color: #ee0a24; }
.bp .value { color: #1989fa; }
.sugar .value { color: #ff976a; }
.temp .value { color: #07c160; }
.oxygen .value { color: #7232dd; }

.stat-row {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding: 12px 0;
  border-bottom: 1px solid #f5f5f5;
}
.stat-row .date { color: #1890ff; font-weight: bold; font-size: 15px; width: 60px; }
.stat-data { display: flex; gap: 16px; font-size: 13px; color: #666; }
.stat-data b { color: #333; }

.upload-popup { padding: 20px; max-height: 85vh; overflow-y: auto; }
.upload-header { display: flex; justify-content: space-between; align-items: center; margin-bottom: 16px; }
.upload-header h3 { font-size: 20px; font-weight: 600; margin: 0; }
</style>
