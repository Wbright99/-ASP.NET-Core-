<script setup lang="ts">
import { ref, onMounted, onUnmounted, nextTick, watch } from 'vue'
import { useUserStore } from '@/store'
import { getConversations, getContacts, getMessages, sendMessage, markChatRead } from '@/api'
import { showToast } from 'vant'

const userStore = useUserStore()
const conversations = ref<any[]>([])
const contacts = ref<any[]>([])
const activeContact = ref<any>(null)
const messages = ref<any[]>([])
const inputText = ref('')
const chatBodyRef = ref<HTMLElement | null>(null)
const msgLoading = ref(false)
const showContacts = ref(false)
const searchKeyword = ref('')
const sending = ref(false)

// 加载会话列表
async function loadConversations() {
  try {
    const res = await getConversations()
    conversations.value = res.data || []
  } catch (e) { console.error('加载会话失败', e) }
}

// 加载联系人列表
async function loadContacts() {
  try {
    const res = await getContacts()
    contacts.value = res.data || []
  } catch (e) { console.error('加载联系人失败', e) }
}

// 选择联系人并加载聊天记录
async function selectContact(contact: any) {
  activeContact.value = contact
  showContacts.value = false
  msgLoading.value = true
  try {
    const cid = contact.contactId || contact.id
    const res = await getMessages(cid)
    messages.value = res.data || []
    await markChatRead(cid)
    await loadConversations()
  } catch (e) { console.error('加载消息失败', e) }
  finally {
    msgLoading.value = false
    await nextTick()
    scrollToBottom()
  }
}

// 从联系人列表选择新联系人
function selectNewContact(contact: any) {
  const cid = contact.contactId || contact.id
  // 检查是否已有会话
  const existing = conversations.value.find(c => c.contactId === cid)
  if (existing) {
    selectContact(existing)
  } else {
    selectContact({
      contactId: cid,
      contactName: contact.contactName || contact.realName,
      contactAvatar: contact.contactAvatar || contact.avatar,
      contactRole: contact.contactRole || contact.role,
    })
  }
}

// 发送消息
async function onSend() {
  if (!inputText.value.trim() || !activeContact.value || sending.value) return
  const text = inputText.value.trim()
  inputText.value = ''
  sending.value = true
  try {
    const res = await sendMessage({
      receiverId: activeContact.value.contactId,
      content: text,
      messageType: 'text',
    })
    messages.value.push(res.data)
    await nextTick()
    scrollToBottom()
    await loadConversations()
  } catch (e) {
    showToast('发送失败')
    inputText.value = text // 恢复输入
  } finally {
    sending.value = false
  }
}

// 定时轮询新消息
let pollTimer: any = null
async function pollMessages() {
  if (!activeContact.value) return
  try {
    const res = await getMessages(activeContact.value.contactId)
    const newMsgs = res.data || []
    if (newMsgs.length !== messages.value.length) {
      messages.value = newMsgs
      await nextTick()
      scrollToBottom()
    }
  } catch { /* */ }
}

function scrollToBottom() {
  if (chatBodyRef.value) {
    chatBodyRef.value.scrollTop = chatBodyRef.value.scrollHeight
  }
}

function formatTime(dateStr: string) {
  if (!dateStr) return ''
  const d = new Date(dateStr)
  const now = new Date()
  const isToday = d.toDateString() === now.toDateString()
  const time = d.toLocaleTimeString('zh-CN', { hour: '2-digit', minute: '2-digit' })
  if (isToday) return time
  return `${d.getMonth() + 1}/${d.getDate()} ${time}`
}

function isSelf(msg: any) {
  return msg.senderId === userStore.user?.id
}

function getRoleTag(role: number) {
  switch (role) {
    case 1: return { text: '管理员', color: '#f5222d' }
    case 2: return { text: '老人', color: '#1890ff' }
    case 3: return { text: '家属', color: '#fa8c16' }
    case 4: return { text: '服务', color: '#52c41a' }
    default: return { text: '', color: '#999' }
  }
}

const filteredContacts = ref<any[]>([])
watch([searchKeyword, contacts], () => {
  if (!searchKeyword.value) {
    filteredContacts.value = contacts.value
  } else {
    const kw = searchKeyword.value.toLowerCase()
    filteredContacts.value = contacts.value.filter(c =>
      c.realName?.toLowerCase().includes(kw) || c.roleName?.includes(kw)
    )
  }
}, { immediate: true })

onMounted(() => {
  loadConversations()
  loadContacts()
  pollTimer = setInterval(pollMessages, 5000)
})

onUnmounted(() => {
  if (pollTimer) clearInterval(pollTimer)
})
</script>

<template>
  <div class="chat-page">
    <!-- 左侧：会话列表 -->
    <div class="chat-sidebar">
      <div class="chat-sidebar-header">
        <h3>消息</h3>
        <van-icon name="add-o" size="22" class="add-btn" @click="showContacts = true" />
      </div>

      <div class="conversation-list">
        <div
          v-for="conv in conversations"
          :key="conv.contactId"
          class="conv-item"
          :class="{ active: activeContact?.contactId === conv.contactId }"
          @click="selectContact(conv)"
        >
          <div class="conv-avatar">
            <div class="avatar-circle">
              <van-icon name="manager" size="28" />
            </div>
            <van-badge v-if="conv.unreadCount > 0" :content="conv.unreadCount > 99 ? '99+' : conv.unreadCount" class="unread-badge" />
          </div>
          <div class="conv-info">
            <div class="conv-top">
              <span class="conv-name">{{ conv.contactName }}</span>
              <span class="conv-time">{{ formatTime(conv.lastMessageTime) }}</span>
            </div>
            <p class="conv-last">{{ conv.lastMessage || '暂无消息' }}</p>
          </div>
        </div>

        <div class="empty-hint" v-if="conversations.length === 0">
          <van-icon name="chat-o" size="40" color="#ddd" />
          <p>暂无会话</p>
          <van-button type="primary" plain size="small" round @click="showContacts = true">新建会话</van-button>
        </div>
      </div>
    </div>

    <!-- 右侧：聊天区域 -->
    <div class="chat-main">
      <template v-if="activeContact">
        <!-- 聊天头部 -->
        <div class="chat-header">
          <div class="chat-header-left">
            <van-icon name="manager" size="22" color="#1890ff" />
            <span class="chat-header-name">{{ activeContact.contactName }}</span>
            <van-tag :color="getRoleTag(activeContact.contactRole).color" plain>
              {{ getRoleTag(activeContact.contactRole).text }}
            </van-tag>
          </div>
        </div>

        <!-- 消息区域 -->
        <div class="chat-body" ref="chatBodyRef">
          <van-loading v-if="msgLoading" class="chat-loading" size="24px">加载中...</van-loading>
          <template v-else>
            <div v-for="msg in messages" :key="msg.id" class="message-row" :class="{ self: isSelf(msg) }">
              <div class="message-bubble" :class="{ self: isSelf(msg) }">
                <div class="message-sender" v-if="!isSelf(msg)">{{ msg.senderName }}</div>
                <div class="message-text">{{ msg.content }}</div>
                <div class="message-time">{{ formatTime(msg.createdAt) }}</div>
              </div>
            </div>
            <van-empty v-if="messages.length === 0" description="开始聊天吧" image-size="80" />
          </template>
        </div>

        <!-- 输入区域 -->
        <div class="chat-footer">
          <van-field
            v-model="inputText"
            placeholder="输入消息..."
            class="chat-input"
            @keyup.enter="onSend"
            clearable
          />
          <van-button type="primary" size="small" round class="send-btn" @click="onSend" :loading="sending" :disabled="!inputText.trim()">
            发送
          </van-button>
        </div>
      </template>

      <!-- 未选择联系人 -->
      <div class="chat-empty" v-else>
        <van-icon name="chat-o" size="80" color="#e0e0e0" />
        <h3>消息中心</h3>
        <p>选择一个会话开始聊天</p>
        <van-button type="primary" plain round @click="showContacts = true">选择联系人</van-button>
      </div>
    </div>

    <!-- 联系人弹窗 -->
    <van-popup v-model:show="showContacts" position="left" :style="{ width: '340px', height: '100%' }">
      <div class="contacts-popup">
        <div class="contacts-popup-header">
          <h3>联系人</h3>
          <van-icon name="cross" size="22" @click="showContacts = false" class="close-btn" />
        </div>
        <van-search v-model="searchKeyword" placeholder="搜索联系人" shape="round" />
        <div class="contacts-list">
          <div
            v-for="c in filteredContacts"
            :key="c.id"
            class="contact-item"
            @click="selectNewContact(c)"
          >
            <div class="avatar-circle">
              <van-icon name="manager" size="28" />
            </div>
            <div class="contact-info">
              <span class="contact-name">{{ c.realName }}</span>
              <span class="contact-role">{{ c.roleName }}</span>
            </div>
          </div>
          <van-empty v-if="filteredContacts.length === 0" description="暂无联系人" image-size="60" />
        </div>
      </div>
    </van-popup>
  </div>
</template>

<style scoped>
.chat-page {
  display: flex;
  height: calc(100vh - 110px);
  background: #fff;
  border-radius: 12px;
  overflow: hidden;
  box-shadow: 0 2px 12px rgba(0,0,0,0.08);
}

/* 左侧 */
.chat-sidebar {
  width: 300px;
  border-right: 1px solid #f0f0f0;
  display: flex;
  flex-direction: column;
  flex-shrink: 0;
}
.chat-sidebar-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding: 16px 20px;
  border-bottom: 1px solid #f0f0f0;
  background: #fafafa;
}
.chat-sidebar-header h3 { font-size: 16px; font-weight: 600; color: #333; margin: 0; }
.add-btn { cursor: pointer; color: #1890ff; }
.add-btn:hover { color: #40a9ff; }

.conversation-list { flex: 1; overflow-y: auto; }
.conv-item {
  display: flex;
  align-items: center;
  gap: 12px;
  padding: 12px 20px;
  cursor: pointer;
  transition: background 0.15s;
  border-bottom: 1px solid #fafafa;
}
.conv-item:hover { background: #f5f7fa; }
.conv-item.active { background: #e6f7ff; border-left: 3px solid #1890ff; }
.conv-avatar { position: relative; flex-shrink: 0; }
.avatar-circle {
  width: 44px;
  height: 44px;
  border-radius: 50%;
  background: #e6f7ff;
  display: flex;
  align-items: center;
  justify-content: center;
  color: #1890ff;
}
.unread-badge { position: absolute; top: -4px; right: -4px; }
.conv-info { flex: 1; min-width: 0; }
.conv-top { display: flex; justify-content: space-between; align-items: center; margin-bottom: 4px; }
.conv-name { font-size: 15px; font-weight: 500; color: #333; }
.conv-time { font-size: 12px; color: #ccc; }
.conv-last { font-size: 13px; color: #999; white-space: nowrap; overflow: hidden; text-overflow: ellipsis; margin: 0; }

.empty-hint {
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  padding: 60px 20px;
  gap: 12px;
}
.empty-hint p { color: #ccc; font-size: 14px; margin: 0; }

/* 右侧 */
.chat-main {
  flex: 1;
  display: flex;
  flex-direction: column;
  background: #f5f7fa;
}
.chat-header {
  display: flex;
  align-items: center;
  justify-content: space-between;
  padding: 14px 20px;
  background: #fff;
  border-bottom: 1px solid #f0f0f0;
  flex-shrink: 0;
}
.chat-header-left { display: flex; align-items: center; gap: 10px; }
.chat-header-name { font-size: 16px; font-weight: 600; color: #333; }

.chat-body {
  flex: 1;
  overflow-y: auto;
  padding: 20px;
  display: flex;
  flex-direction: column;
  gap: 16px;
}
.chat-loading { margin: auto; }

.message-row { display: flex; }
.message-row.self { justify-content: flex-end; }
.message-bubble {
  max-width: 60%;
  padding: 10px 14px;
  border-radius: 12px;
  background: #fff;
  box-shadow: 0 1px 4px rgba(0,0,0,0.06);
}
.message-bubble.self {
  background: #1890ff;
  color: #fff;
  border-bottom-right-radius: 4px;
}
.message-bubble:not(.self) { border-bottom-left-radius: 4px; }
.message-sender { font-size: 12px; color: #1890ff; margin-bottom: 4px; font-weight: 500; }
.message-text { font-size: 15px; line-height: 1.6; word-break: break-word; }
.message-time { font-size: 11px; color: rgba(0,0,0,0.3); margin-top: 4px; text-align: right; }
.message-bubble.self .message-time { color: rgba(255,255,255,0.65); }

.chat-empty {
  flex: 1;
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  gap: 12px;
}
.chat-empty h3 { font-size: 20px; color: #999; margin: 8px 0 0; }
.chat-empty p { font-size: 14px; color: #ccc; margin: 0; }

.chat-footer {
  display: flex;
  align-items: center;
  gap: 12px;
  padding: 12px 20px;
  background: #fff;
  border-top: 1px solid #f0f0f0;
  flex-shrink: 0;
}
.chat-input {
  flex: 1;
  background: #f5f7fa;
  border-radius: 20px;
}
.send-btn { flex-shrink: 0; min-width: 70px; }

/* 联系人弹窗 */
.contacts-popup { height: 100%; display: flex; flex-direction: column; background: #fff; }
.contacts-popup-header {
  display: flex; justify-content: space-between; align-items: center;
  padding: 16px 20px; border-bottom: 1px solid #f0f0f0;
}
.contacts-popup-header h3 { margin: 0; font-size: 16px; }
.close-btn { cursor: pointer; color: #999; }
.contacts-list { flex: 1; overflow-y: auto; }
.contact-item {
  display: flex; align-items: center; gap: 12px;
  padding: 12px 20px; cursor: pointer;
  transition: background 0.15s;
  border-bottom: 1px solid #fafafa;
}
.contact-item:hover { background: #f5f7fa; }
.contact-info { display: flex; flex-direction: column; gap: 2px; }
.contact-name { font-size: 15px; font-weight: 500; color: #333; }
.contact-role { font-size: 12px; color: #999; }
</style>
