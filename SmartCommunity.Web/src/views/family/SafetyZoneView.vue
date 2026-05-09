<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { useRoute } from 'vue-router'
import { showToast } from 'vant'
import { getSafetyZones, createSafetyZone, toggleSafetyZone, deleteSafetyZone } from '@/api'

const route = useRoute()
const elderlyId = Number(route.params.elderlyId)
const zones = ref<any[]>([])
const showAdd = ref(false)
const form = ref({ elderlyId, name: '', centerLng: 116.397, centerLat: 39.908, radius: 500 })

onMounted(loadZones)

async function loadZones() {
  const res = await getSafetyZones(elderlyId)
  zones.value = res.data
}

const onAdd = async () => {
  if (!form.value.name) { showToast('请输入名称'); return }
  await createSafetyZone(form.value)
  showToast('添加成功')
  showAdd.value = false
  loadZones()
}

const onToggle = async (id: number) => {
  await toggleSafetyZone(id)
  loadZones()
}

const onDelete = async (id: number) => {
  await deleteSafetyZone(id)
  showToast('已删除')
  loadZones()
}
</script>

<template>
  <div class="zone-page">
    <van-cell-group inset v-for="zone in zones" :key="zone.id" style="margin:12px">
      <van-cell :title="zone.name" :label="`半径: ${zone.radius}m`">
        <template #right-icon>
          <van-switch :model-value="zone.isActive" size="24" @update:model-value="onToggle(zone.id)" />
        </template>
      </van-cell>
      <van-cell title="中心坐标" :label="`${zone.centerLng}, ${zone.centerLat}`" />
      <van-cell>
        <van-button size="small" type="danger" plain @click="onDelete(zone.id)">删除</van-button>
      </van-cell>
    </van-cell-group>

    <van-empty v-if="zones.length === 0" description="暂无安全区域" />
    <div style="padding:16px">
      <van-button type="primary" block round @click="showAdd = true">添加安全区域</van-button>
    </div>

    <van-popup v-model:show="showAdd" round position="bottom" :style="{ maxHeight: '80vh' }" safe-area-inset-bottom>
      <div style="padding:24px 16px">
      <h3 style="text-align:center;margin-bottom:16px">添加安全区域</h3>
      <van-cell-group inset>
        <van-field v-model="form.name" label="名称" placeholder="如：家附近" />
        <van-field v-model="form.radius" label="半径(米)" type="number" />
        <van-field v-model="form.centerLng" label="经度" type="number" />
        <van-field v-model="form.centerLat" label="纬度" type="number" />
      </van-cell-group>
      <van-button type="primary" block round style="margin-top:16px" @click="onAdd">确认添加</van-button>
      </div>
    </van-popup>
  </div>
</template>

<style scoped>
.zone-page { padding-bottom: 80px; }
</style>
