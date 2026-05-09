<script setup lang="ts">
import { ref, onMounted, computed } from 'vue'
import { useRouter } from 'vue-router'
import { getDashboard, getOrderStats, getWorkerIncome } from '@/api'
import { showToast } from 'vant'

const router = useRouter()
const dashboard = ref<any>(null)
const orderStats = ref<any[]>([])
const workerIncome = ref<any[]>([])
const loading = ref(true)

onMounted(async () => {
  try {
    const [dashRes, statsRes, incomeRes] = await Promise.all([
      getDashboard(),
      getOrderStats(7),
      getWorkerIncome(),
    ])
    dashboard.value = dashRes.data
    orderStats.value = statsRes.data
    workerIncome.value = incomeRes.data
  } catch (e: any) {
    showToast(e?.message || '加载数据看板失败')
  }
  finally { loading.value = false }
})

// 计算完成率
const completionRate = computed(() => {
  if (!dashboard.value || dashboard.value.totalOrders === 0) return 0
  return Math.round((dashboard.value.completedOrders / dashboard.value.totalOrders) * 100)
})

// 今日收入
const todayRevenue = computed(() => dashboard.value?.todayRevenue || 0)

// 图表数据 - 用CSS条形图模拟
const maxOrders = computed(() => Math.max(...orderStats.value.map(s => s.totalOrders), 1))
</script>

<template>
  <div class="dashboard">
    <!-- 顶部概览卡片 -->
    <div class="overview-row">
      <div class="overview-card primary">
        <div class="overview-icon"><van-icon name="friends-o" size="28" /></div>
        <div class="overview-info">
          <span class="ov-value">{{ dashboard?.totalElderly ?? 0 }}</span>
          <span class="ov-label">老人总数</span>
        </div>
      </div>
      <div class="overview-card success">
        <div class="overview-icon"><van-icon name="manager-o" size="28" /></div>
        <div class="overview-info">
          <span class="ov-value">{{ dashboard?.totalWorkers ?? 0 }}</span>
          <span class="ov-label">服务人员</span>
        </div>
      </div>
      <div class="overview-card warning">
        <div class="overview-icon"><van-icon name="orders-o" size="28" /></div>
        <div class="overview-info">
          <span class="ov-value">{{ dashboard?.totalOrders ?? 0 }}</span>
          <span class="ov-label">总订单</span>
        </div>
      </div>
      <div class="overview-card danger">
        <div class="overview-icon"><van-icon name="gold-coin-o" size="28" /></div>
        <div class="overview-info">
          <span class="ov-value">¥{{ dashboard?.totalRevenue ?? 0 }}</span>
          <span class="ov-label">总收入</span>
        </div>
      </div>
    </div>

    <!-- 次要统计 -->
    <div class="sub-stats">
      <div class="sub-stat">
        <van-circle :current-rate="completionRate" :rate="completionRate" :speed="50" :text="`${completionRate}%`" :size="80" color="#52c41a" />
        <span class="sub-label">完成率</span>
      </div>
      <div class="sub-stat">
        <div class="sub-value pending">{{ dashboard?.pendingOrders ?? 0 }}</div>
        <span class="sub-label">待派单</span>
      </div>
      <div class="sub-stat">
        <div class="sub-value alarm">{{ dashboard?.activeAlarms ?? 0 }}</div>
        <span class="sub-label">未处理告警</span>
      </div>
      <div class="sub-stat">
        <div class="sub-value today">{{ dashboard?.todayOrders ?? 0 }}</div>
        <span class="sub-label">今日订单</span>
      </div>
      <div class="sub-stat">
        <div class="sub-value revenue">¥{{ todayRevenue }}</div>
        <span class="sub-label">今日收入</span>
      </div>
    </div>

    <div class="charts-row">
      <!-- 订单趋势图 -->
      <div class="page-card chart-card">
        <div class="card-header">
          <h3>近7天订单趋势</h3>
          <van-button plain type="primary" size="mini" @click="router.push('/admin/orders')">查看全部</van-button>
        </div>
        <div class="bar-chart" v-if="orderStats.length > 0">
          <div class="bar-item" v-for="s in orderStats" :key="s.date">
            <div class="bar-wrapper">
              <div class="bar total" :style="{ height: `${(s.totalOrders / maxOrders) * 100}%` }">
                <span class="bar-tooltip">{{ s.totalOrders }}</span>
              </div>
              <div class="bar completed" :style="{ height: `${(s.completedOrders / maxOrders) * 100}%` }">
                <span class="bar-tooltip">{{ s.completedOrders }}</span>
              </div>
            </div>
            <span class="bar-label">{{ s.date.slice(5) }}</span>
            <span class="bar-revenue">¥{{ s.revenue }}</span>
          </div>
        </div>
        <van-empty v-else description="暂无数据" image-size="60" />
        <div class="chart-legend">
          <span class="legend-item"><i class="dot total"></i> 总订单</span>
          <span class="legend-item"><i class="dot completed"></i> 已完成</span>
        </div>
      </div>

      <!-- 服务人员排行 -->
      <div class="page-card chart-card">
        <div class="card-header">
          <h3>服务人员收入排行</h3>
        </div>
        <div class="rank-list" v-if="workerIncome.length > 0">
          <div class="rank-item" v-for="(w, i) in workerIncome.slice(0, 8)" :key="w.workerId">
            <span class="rank-no" :class="{ top: i < 3 }">{{ i + 1 }}</span>
            <span class="rank-name">{{ w.workerName }}</span>
            <div class="rank-bar-wrapper">
              <div class="rank-bar" :style="{ width: `${(w.totalIncome / Math.max(...workerIncome.map(x => x.totalIncome), 1)) * 100}%` }"></div>
            </div>
            <span class="rank-income">¥{{ w.totalIncome }}</span>
            <span class="rank-orders">{{ w.completedOrders }}单</span>
            <van-rate :model-value="w.averageRating" :size="12" color="#ffd21e" void-icon="star" void-color="#eee" readonly allow-half />
          </div>
        </div>
        <van-empty v-else description="暂无数据" image-size="60" />
      </div>
    </div>

    <!-- 快捷操作 -->
    <div class="page-card">
      <div class="card-header">
        <h3>快捷操作</h3>
      </div>
      <div class="quick-actions">
        <div class="quick-item" @click="router.push('/admin/orders')">
          <van-icon name="todo-list-o" size="24" color="#1890ff" />
          <span>工单调度</span>
        </div>
        <div class="quick-item" @click="router.push('/admin/alarms')">
          <van-icon name="bell" size="24" color="#f5222d" />
          <span>告警处理</span>
        </div>
        <div class="quick-item" @click="router.push('/admin/services')">
          <van-icon name="gem-o" size="24" color="#52c41a" />
          <span>服务管理</span>
        </div>
        <div class="quick-item" @click="router.push('/admin/users')">
          <van-icon name="friends-o" size="24" color="#722ed1" />
          <span>用户管理</span>
        </div>
        <div class="quick-item" @click="router.push('/admin/chat')">
          <van-icon name="chat-o" size="24" color="#fa8c16" />
          <span>消息中心</span>
        </div>
      </div>
    </div>
  </div>
</template>

<style scoped>
.dashboard { }

/* 顶部卡片 */
.overview-row {
  display: grid;
  grid-template-columns: repeat(4, 1fr);
  gap: 16px;
  margin-bottom: 20px;
}
.overview-card {
  border-radius: 12px;
  padding: 20px;
  display: flex;
  align-items: center;
  gap: 16px;
  color: #fff;
  transition: transform 0.2s;
}
.overview-card:hover { transform: translateY(-2px); }
.overview-card.primary { background: linear-gradient(135deg, #1890ff, #36cfc9); }
.overview-card.success { background: linear-gradient(135deg, #52c41a, #73d13d); }
.overview-card.warning { background: linear-gradient(135deg, #fa8c16, #ffc53d); }
.overview-card.danger { background: linear-gradient(135deg, #f5222d, #ff7a45); }
.overview-icon { opacity: 0.85; }
.ov-value { display: block; font-size: 26px; font-weight: bold; line-height: 1.2; }
.ov-label { display: block; font-size: 13px; opacity: 0.85; margin-top: 2px; }

/* 次要统计 */
.sub-stats {
  display: flex;
  justify-content: space-around;
  background: #fff;
  border-radius: 12px;
  padding: 20px;
  margin-bottom: 20px;
  box-shadow: 0 2px 8px rgba(0,0,0,0.04);
}
.sub-stat {
  display: flex;
  flex-direction: column;
  align-items: center;
  gap: 8px;
}
.sub-value {
  font-size: 28px;
  font-weight: bold;
}
.sub-value.pending { color: #fa8c16; }
.sub-value.alarm { color: #f5222d; }
.sub-value.today { color: #1890ff; }
.sub-value.revenue { color: #52c41a; }
.sub-label { font-size: 13px; color: #999; }

/* 图表行 */
.charts-row {
  display: grid;
  grid-template-columns: 1fr 1fr;
  gap: 20px;
  margin-bottom: 20px;
}
.page-card {
  background: #fff;
  border-radius: 12px;
  padding: 24px;
  box-shadow: 0 2px 8px rgba(0,0,0,0.04);
}
.card-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 20px;
}
.card-header h3 { font-size: 18px; font-weight: 600; margin: 0; }

/* 条形图 */
.bar-chart {
  display: flex;
  justify-content: space-around;
  align-items: flex-end;
  height: 200px;
  padding: 0 8px;
}
.bar-item {
  display: flex;
  flex-direction: column;
  align-items: center;
  gap: 6px;
  flex: 1;
}
.bar-wrapper {
  display: flex;
  gap: 4px;
  align-items: flex-end;
  height: 160px;
  width: 100%;
  justify-content: center;
}
.bar {
  width: 24px;
  border-radius: 4px 4px 0 0;
  position: relative;
  transition: height 0.6s ease;
  min-height: 4px;
}
.bar.total { background: #91d5ff; }
.bar.completed { background: #1890ff; }
.bar-tooltip {
  position: absolute;
  top: -20px;
  left: 50%;
  transform: translateX(-50%);
  font-size: 11px;
  color: #666;
  white-space: nowrap;
}
.bar-label { font-size: 12px; color: #999; }
.bar-revenue { font-size: 11px; color: #52c41a; font-weight: 500; }
.chart-legend { display: flex; gap: 20px; justify-content: center; margin-top: 16px; }
.legend-item { font-size: 13px; color: #666; display: flex; align-items: center; gap: 6px; }
.dot { width: 12px; height: 12px; border-radius: 3px; display: inline-block; }
.dot.total { background: #91d5ff; }
.dot.completed { background: #1890ff; }

/* 排行榜 */
.rank-list { display: flex; flex-direction: column; gap: 12px; }
.rank-item {
  display: flex;
  align-items: center;
  gap: 10px;
  padding: 10px 0;
  border-bottom: 1px solid #f5f5f5;
}
.rank-no {
  width: 24px;
  height: 24px;
  border-radius: 50%;
  background: #f5f5f5;
  display: flex;
  align-items: center;
  justify-content: center;
  font-size: 13px;
  font-weight: 600;
  color: #999;
  flex-shrink: 0;
}
.rank-no.top { background: #fff7e6; color: #fa8c16; }
.rank-name { font-size: 14px; font-weight: 500; width: 60px; flex-shrink: 0; }
.rank-bar-wrapper { flex: 1; height: 8px; background: #f5f5f5; border-radius: 4px; overflow: hidden; }
.rank-bar { height: 100%; background: linear-gradient(90deg, #1890ff, #36cfc9); border-radius: 4px; transition: width 0.6s; }
.rank-income { font-size: 14px; font-weight: 600; color: #f5222d; width: 70px; text-align: right; flex-shrink: 0; }
.rank-orders { font-size: 12px; color: #999; width: 40px; flex-shrink: 0; }

/* 快捷操作 */
.quick-actions {
  display: flex;
  gap: 16px;
}
.quick-item {
  flex: 1;
  display: flex;
  flex-direction: column;
  align-items: center;
  gap: 10px;
  padding: 20px;
  background: #fafafa;
  border-radius: 10px;
  cursor: pointer;
  transition: all 0.2s;
}
.quick-item:hover {
  background: #e6f7ff;
  transform: translateY(-2px);
}
.quick-item span { font-size: 14px; color: #666; }
</style>
