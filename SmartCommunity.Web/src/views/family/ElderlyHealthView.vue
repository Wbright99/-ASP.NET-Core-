<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { useRoute } from 'vue-router'
import { getHealthData, getHealthStats } from '@/api'

const route = useRoute()
const elderlyId = Number(route.params.elderlyId)
const healthList = ref<any[]>([])
const stats = ref<any[]>([])

onMounted(async () => {
  try {
    const [dataRes, statsRes] = await Promise.all([
      getHealthData(elderlyId, {}),
      getHealthStats(elderlyId, 7),
    ])
    healthList.value = dataRes.data
    stats.value = statsRes.data
  } catch { /* */ }
})
</script>

<template>
  <div class="health-view">
    <div class="card" v-if="healthList.length > 0">
      <h3 style="margin-bottom:12px">最新健康数据</h3>
      <div class="health-grid">
        <div class="health-item"><span class="value heart">{{ healthList[0]?.heartRate || '--' }}</span><span class="label">心率</span></div>
        <div class="health-item"><span class="value bp">{{ healthList[0]?.bloodPressureHigh }}/{{ healthList[0]?.bloodPressureLow }}</span><span class="label">血压</span></div>
        <div class="health-item"><span class="value sugar">{{ healthList[0]?.bloodSugar || '--' }}</span><span class="label">血糖</span></div>
        <div class="health-item"><span class="value temp">{{ healthList[0]?.bodyTemperature || '--' }}</span><span class="label">体温</span></div>
        <div class="health-item"><span class="value oxygen">{{ healthList[0]?.bloodOxygen || '--' }}%</span><span class="label">血氧</span></div>
      </div>
    </div>

    <div class="card" v-if="stats.length > 0">
      <h3 style="margin-bottom:12px">近7天趋势</h3>
      <div class="stat-row" v-for="s in stats" :key="s.date">
        <span class="date">{{ s.date }}</span>
        <span>心率 {{ s.avgHeartRate?.toFixed(0) || '--' }}</span>
        <span>血压 {{ s.avgBloodPressureHigh?.toFixed(0) || '--' }}</span>
      </div>
    </div>

    <van-empty v-if="healthList.length === 0" description="暂无健康数据" />
  </div>
</template>

<style scoped>
.health-view { padding: 12px; }
.health-grid { display: grid; grid-template-columns: repeat(2, 1fr); gap: 12px; }
.health-item { background: #f7f8fa; border-radius: 12px; padding: 16px; text-align: center; }
.health-item .value { display: block; font-size: 24px; font-weight: bold; }
.health-item .label { font-size: 13px; color: #999; }
.heart { color: #ee0a24; } .bp { color: #1989fa; } .sugar { color: #ff976a; }
.temp { color: #07c160; } .oxygen { color: #7232dd; }
.stat-row { display: flex; justify-content: space-between; padding: 10px 0; border-bottom: 1px solid #f5f5f5; font-size: 14px; }
.stat-row .date { color: #1989fa; font-weight: bold; }
</style>
