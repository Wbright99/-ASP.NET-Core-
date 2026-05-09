<script setup lang="ts">
import { ref, onMounted, computed } from 'vue'
import { getMyWorkRecords } from '@/api'

const records = ref<any[]>([])
const loading = ref(false)

onMounted(loadRecords)

async function loadRecords() {
  loading.value = true
  try {
    const res = await getMyWorkRecords()
    records.value = res.data || []
  } finally { loading.value = false }
}

const totalIncome = computed(() => records.value.reduce((sum, r) => sum + (r.amount || 0), 0))
const avgRating = computed(() => {
  const rated = records.value.filter(r => r.rating)
  if (rated.length === 0) return 0
  return (rated.reduce((sum, r) => sum + r.rating, 0) / rated.length).toFixed(1)
})
</script>

<template>
  <div class="records-page">
    <!-- 统计概览 -->
    <div class="stats-bar">
      <div class="stat-item">
        <span class="stat-value">{{ records.length }}</span>
        <span class="stat-label">总订单</span>
      </div>
      <div class="stat-item">
        <span class="stat-value">¥{{ totalIncome.toFixed(0) }}</span>
        <span class="stat-label">总收入</span>
      </div>
      <div class="stat-item">
        <span class="stat-value">{{ avgRating || '--' }}</span>
        <span class="stat-label">平均评分</span>
      </div>
    </div>

    <van-pull-refresh v-model="loading" @refresh="loadRecords">
      <div class="record-card" v-for="r in records" :key="r.id">
        <div class="record-header">
          <h3>{{ r.serviceName }}</h3>
          <van-tag v-if="r.rating" type="warning" plain>
            <van-icon name="star" size="12" /> {{ r.rating }}
          </van-tag>
        </div>
        <div class="record-body">
          <p><van-icon name="contact" size="14" /> 客户: {{ r.elderlyName }}</p>
          <p><van-icon name="orders-o" size="14" /> 工单号: {{ r.orderNo }}</p>
          <p v-if="r.checkInTime"><van-icon name="clock-o" size="14" /> 签到: {{ new Date(r.checkInTime).toLocaleString() }}</p>
        </div>
        <div class="record-footer">
          <span class="record-amount">¥{{ r.amount }}</span>
        </div>
      </div>
      <van-empty v-if="records.length === 0 && !loading" description="暂无工作记录" image-size="80" />
    </van-pull-refresh>
  </div>
</template>

<style scoped>
.records-page { padding-bottom: 80px; }

.stats-bar {
  display: flex;
  justify-content: space-around;
  background: #fff;
  border-radius: 12px;
  padding: 20px;
  margin-bottom: 16px;
  box-shadow: 0 2px 8px rgba(0,0,0,0.04);
}
.stat-item { text-align: center; }
.stat-value { display: block; font-size: 22px; font-weight: bold; color: #07c160; }
.stat-label { display: block; font-size: 13px; color: #999; margin-top: 4px; }

.record-card {
  background: #fff;
  border-radius: 12px;
  padding: 18px 20px;
  margin-bottom: 12px;
  box-shadow: 0 2px 8px rgba(0,0,0,0.04);
  border: 1px solid #f0f0f0;
}
.record-header { display: flex; justify-content: space-between; align-items: center; margin-bottom: 10px; }
.record-header h3 { font-size: 17px; font-weight: 600; margin: 0; color: #333; }
.record-body p { font-size: 13px; color: #666; margin: 0 0 6px; display: flex; align-items: center; gap: 6px; }
.record-footer {
  display: flex;
  justify-content: flex-end;
  margin-top: 10px;
  padding-top: 10px;
  border-top: 1px solid #f5f5f5;
}
.record-amount { font-size: 20px; font-weight: bold; color: #ee0a24; }
</style>
