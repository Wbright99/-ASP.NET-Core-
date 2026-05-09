<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { showToast } from 'vant'
import { getAlarmsPaged, handleAlarm } from '@/api'

const alarms = ref<any[]>([])
const loading = ref(false)

const levelMap: Record<number, { text: string; color: string }> = {
  0: { text: '信息', color: '#1890ff' },
  1: { text: '警告', color: '#fa8c16' },
  2: { text: '紧急', color: '#f5222d' },
}
const typeMap: Record<number, string> = { 1: 'SOS紧急呼叫', 2: '健康异常', 3: '越界报警', 4: '设备故障' }

onMounted(loadAlarms)

async function loadAlarms() {
  loading.value = true
  try {
    const res = await getAlarmsPaged({ pageSize: 50 })
    alarms.value = res.data.items
  } finally { loading.value = false }
}

const handleRemark = ref('')
const showHandle = ref(false)
const handleId = ref(0)

const onHandle = (id: number) => {
  handleId.value = id
  handleRemark.value = ''
  showHandle.value = true
}

const onSubmitHandle = async () => {
  try {
    await handleAlarm(handleId.value, { handlerRemark: handleRemark.value })
    showToast({ type: 'success', message: '已处理' })
    showHandle.value = false
    loadAlarms()
  } catch { showToast('处理失败') }
}

const unhandledCount = ref(0)
const handledCount = ref(0)
const activeTab = ref(0)
</script>

<template>
  <div class="alarms-page">
    <div class="page-card">
      <div class="card-header">
        <h3>告警管理</h3>
        <p>查看和处理系统告警信息</p>
      </div>

      <van-tabs v-model:active="activeTab" type="card">
        <van-tab title="未处理告警">
          <div class="alarm-list">
            <div
              class="alarm-item"
              v-for="a in alarms.filter(x => !x.isHandled)"
              :key="a.id"
              :class="{ critical: a.alarmLevel === 2 }"
            >
              <div class="alarm-icon" :style="{ background: a.alarmLevel === 2 ? '#fff1f0' : '#fff7e6' }">
                <van-icon :name="a.alarmType === 1 ? 'warning-o' : 'bell'" size="24" :color="levelMap[a.alarmLevel]?.color" />
              </div>
              <div class="alarm-body">
                <div class="alarm-top">
                  <van-tag :color="levelMap[a.alarmLevel]?.color" plain>{{ levelMap[a.alarmLevel]?.text }}</van-tag>
                  <van-tag type="default" plain>{{ typeMap[a.alarmType] }}</van-tag>
                  <span class="alarm-time">{{ new Date(a.createdAt).toLocaleString() }}</span>
                </div>
                <h4>{{ a.title }}</h4>
                <p>{{ a.content }} | 用户: {{ a.userName }}</p>
              </div>
              <van-button size="small" type="primary" @click="onHandle(a.id)">处理</van-button>
            </div>
            <van-empty v-if="alarms.filter(x => !x.isHandled).length === 0" description="暂无未处理告警" />
          </div>
        </van-tab>
        <van-tab title="全部告警">
          <div class="alarm-list">
            <div class="alarm-item" v-for="a in alarms" :key="a.id">
              <div class="alarm-icon" :style="{ background: a.isHandled ? '#f6ffed' : '#fff1f0' }">
                <van-icon :name="a.isHandled ? 'checked' : 'warning-o'" size="24" :color="a.isHandled ? '#52c41a' : '#f5222d'" />
              </div>
              <div class="alarm-body">
                <div class="alarm-top">
                  <van-tag :color="levelMap[a.alarmLevel]?.color" plain>{{ levelMap[a.alarmLevel]?.text }}</van-tag>
                  <van-tag v-if="a.isHandled" type="success" plain>已处理</van-tag>
                  <van-tag v-else type="danger" plain>未处理</van-tag>
                  <span class="alarm-time">{{ new Date(a.createdAt).toLocaleString() }}</span>
                </div>
                <h4>{{ a.title }}</h4>
                <p>{{ a.content }}</p>
              </div>
            </div>
          </div>
        </van-tab>
      </van-tabs>
    </div>

    <van-dialog v-model:show="showHandle" title="处理告警" show-cancel-button @confirm="onSubmitHandle">
      <div style="padding:16px">
        <van-field v-model="handleRemark" type="textarea" placeholder="请输入处理备注" rows="3" autosize />
      </div>
    </van-dialog>
  </div>
</template>

<style scoped>
.alarms-page { }
.page-card {
  background: #fff;
  border-radius: 12px;
  padding: 24px;
  box-shadow: 0 2px 8px rgba(0,0,0,0.04);
}
.card-header { margin-bottom: 16px; }
.card-header h3 { font-size: 20px; font-weight: 600; color: #1a1a2e; margin: 0 0 6px; }
.card-header p { font-size: 14px; color: #999; margin: 0; }

.alarm-list { margin-top: 16px; }
.alarm-item {
  display: flex;
  align-items: flex-start;
  gap: 16px;
  padding: 16px;
  border: 1px solid #f0f0f0;
  border-radius: 10px;
  margin-bottom: 12px;
  transition: all 0.2s;
}
.alarm-item:hover { border-color: #d9d9d9; }
.alarm-item.critical { border-left: 4px solid #f5222d; background: #fffafa; }
.alarm-icon {
  width: 48px;
  height: 48px;
  border-radius: 12px;
  display: flex;
  align-items: center;
  justify-content: center;
  flex-shrink: 0;
}
.alarm-body { flex: 1; }
.alarm-top { display: flex; align-items: center; gap: 8px; margin-bottom: 8px; }
.alarm-time { font-size: 13px; color: #bbb; margin-left: auto; }
.alarm-body h4 { font-size: 16px; font-weight: 600; margin: 0 0 4px; color: #333; }
.alarm-body p { font-size: 14px; color: #666; margin: 0; }
</style>
