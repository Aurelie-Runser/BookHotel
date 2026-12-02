<script setup lang="ts">
import { ref, computed, watch, onMounted, onBeforeUnmount } from 'vue';
import { 
  addMonths, 
  subMonths, 
  startOfMonth, 
  endOfMonth, 
  eachDayOfInterval, 
  startOfWeek, 
  endOfWeek, 
  isSameMonth, 
  isSameDay, 
  isBefore, 
  isAfter, 
  format,
  startOfDay,
} from 'date-fns';
import { fr } from 'date-fns/locale';

const props = defineProps<{
  modelValue: (Date | null)[];
  minDate?: Date;
}>();

const emit = defineEmits<{
  (e: 'update:modelValue', value: (Date | null)[]): void;
}>();

// State
const currentMonth = ref(new Date());
const today = startOfDay(new Date());

// Dropdown
const dropdownRef = ref<HTMLElement | null>(null);
// Dropdown visibility
const isOpen = ref(false);

// Local state for selection before validation
const localValue = ref<(Date | null)[]>([null, null]);

// Sync local value when props change
watch(() => props.modelValue, (newVal) => {
  if (!isOpen.value) {
    localValue.value = [...newVal];
  }
}, { immediate: true });

// Ensure we start with a valid month
onMounted(() => {
  if (props.modelValue[0]) {
    currentMonth.value = startOfMonth(props.modelValue[0]);
  } else if (props.minDate) {
    currentMonth.value = startOfMonth(props.minDate);
  }
});

// Navigation
const nextMonth = () => {
  currentMonth.value = addMonths(currentMonth.value, 1);
};

const prevMonth = () => {
  const newDate = subMonths(currentMonth.value, 1);
  if (props.minDate && isBefore(endOfMonth(newDate), startOfDay(props.minDate))) {
    return;
  }
  currentMonth.value = newDate;
};

// Computed Calendars (2 months)
const calendars = computed(() => {
  return [0, 1].map(offset => {
    const monthDate = addMonths(currentMonth.value, offset);
    const monthStart = startOfMonth(monthDate);
    const monthEnd = endOfMonth(monthDate);
    const startDate = startOfWeek(monthStart, { locale: fr });
    const endDate = endOfWeek(monthEnd, { locale: fr });

    const days = eachDayOfInterval({ start: startDate, end: endDate });

    return {
      date: monthDate,
      days: days.map(day => ({
        date: day,
        isCurrentMonth: isSameMonth(day, monthDate),
        isToday: isSameDay(day, today),
        isDisabled: isDateDisabled(day)
      }))
    };
  });
});

// Helpers
const isDateDisabled = (date: Date) => {
  if (!props.minDate) return isBefore(date, startOfDay(new Date())); // Default to today
  return isBefore(date, startOfDay(props.minDate));
};

const isSelected = (date: Date) => {
  const [start, end] = localValue.value;
  if (start && isSameDay(date, start)) return true;
  if (end && isSameDay(date, end)) return true;
  return false;
};

const isInRange = (date: Date) => {
  const [start, end] = localValue.value;
  if (start && end) {
    return isAfter(date, start) && isBefore(date, end);
  }
  return false;
};

const handleDateClick = (date: Date) => {
  if (isDateDisabled(date)) return;

  const [start, end] = localValue.value;

  // Case 1: No selection or both selected -> Start new selection
  if ((!start && !end) || (start && end)) {
    localValue.value = [date, null];
    return;
  }

  // Case 2: Start selected, selecting End
  if (start && !end) {
    if (isBefore(date, start)) {
      // If clicked before start, make it the new start
      localValue.value = [date, null];
    } else {
      // Valid range
      localValue.value = [start, date];
    }
  }
};

const formatDate = (date: Date) => format(date, 'dd/MM/yyyy', { locale: fr });
const formatMonthYear = (date: Date) => format(date, 'MMMM yyyy', { locale: fr });

// Input display
const inputValue = computed(() => {
  const [start, end] = isOpen.value ? localValue.value : props.modelValue;
  if (!start) return '';
  if (!end) return `${formatDate(start)} - ...`;
  return `${formatDate(start)} - ${formatDate(end)}`;
});

const openPicker = () => {
  localValue.value = [...props.modelValue];
  // If no date selected, center on today or minDate
  if (!localValue.value[0]) {
     if (props.minDate) {
        currentMonth.value = startOfMonth(props.minDate);
     } else {
        currentMonth.value = startOfMonth(new Date());
     }
  } else {
     currentMonth.value = startOfMonth(localValue.value[0]);
  }
  isOpen.value = true;
};

const validateSelection = () => {
    emit('update:modelValue', localValue.value);
    isOpen.value = false;
};

const cancelSelection = () => {
  isOpen.value = false;
  localValue.value = [...props.modelValue];
};

const togglePicker = () => {
    if (isOpen.value) cancelSelection();
    else openPicker();
};

const clearPicker = () => {
  localValue.value = [null, null];
};


const handleEscape = (e: KeyboardEvent) => {
  if (e.key === 'Escape' && isOpen.value) {
    cancelSelection();
  }
};

const handleClickOutside = (e: MouseEvent) => {
  if (!isOpen.value) return;

  const el = dropdownRef.value;
  if (!el) return;

  if (!el.contains(e.target as Node)) {
    cancelSelection();
  }
};

onMounted(() => {
  globalThis.addEventListener('keydown', handleEscape);
  globalThis.addEventListener('mousedown', handleClickOutside);
});

onBeforeUnmount(() => {
  globalThis.removeEventListener('keydown', handleEscape);
  globalThis.removeEventListener('mousedown', handleClickOutside);
});
</script>

<template>
  <div class="relative w-full">
    <!-- Input Trigger -->
    <div @click="togglePicker" class="relative cursor-pointer">
      <input
        type="text"
        id="date-picker" 
        name="date-picker" 
        readonly
        :value="inputValue"
        placeholder="Sélectionnez les dates"
        class="w-full p-3 pl-10 border border-gray-300 rounded-md outline-none transition cursor-pointer bg-white"
      />
      <span aria-hidden="true" focusable="false" class="absolute left-3 top-1/2 -translate-y-1/2 text-gray-400">
        <svg xmlns="http://www.w3.org/2000/svg" class="h-5 w-5" fill="none" viewBox="0 0 24 24" stroke="currentColor">
          <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M8 7V3m8 4V3m-9 8h10M5 21h14a2 2 0 002-2V7a2 2 0 00-2-2H5a2 2 0 00-2 2v12a2 2 0 002 2z" />
        </svg>
      </span>
    </div>

    <!-- Dropdown Calendar -->
    <div v-if="isOpen" ref="dropdownRef"
      role="dialog" aria-modal="true" aria-label="Sélecteur de dates"
      class="absolute z-50 top-full left-0 mt-2 bg-white rounded-lg shadow-xl border border-gray-100 p-4 w-full max-w-[90vw]">

      <!-- Header / Controls -->
      <header class="flex justify-between items-center mb-4 px-2">
        <button type="button" aria-label="Mois précédent" @click.stop="prevMonth" class="p-2 hover:bg-gray-100 rounded-full transition text-gray-600">
          <svg aria-hidden="true" focusable="false" xmlns="http://www.w3.org/2000/svg" class="h-5 w-5" fill="none" viewBox="0 0 24 24" stroke="currentColor">
            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M15 19l-7-7 7-7" />
          </svg>
        </button>
        <button type="button" aria-label="Mois suivant" @click.stop="nextMonth" class="p-2 hover:bg-gray-100 rounded-full transition text-gray-600">
          <svg aria-hidden="true" focusable="false" xmlns="http://www.w3.org/2000/svg" class="h-5 w-5" fill="none" viewBox="0 0 24 24" stroke="currentColor">
            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 5l7 7-7 7" />
          </svg>
        </button>
      </header>

      <main class="flex flex-col md:flex-row gap-8">
        <!-- Calendars -->
        <div v-for="(calendar, index) in calendars" :key="index" class="flex-1">
          <h3 class="text-center font-semibold text-gray-800 mb-4 capitalize">
            {{ formatMonthYear(calendar.date) }}
          </h3>

          <!-- Weekdays -->
          <div class="grid grid-cols-7 mb-2">
            <span v-for="day in ['Lun', 'Mar', 'Mer', 'Jeu', 'Ven', 'Sam', 'Dim']" :key="day"
              class="text-sm font-medium text-gray-400 text-center">
              {{ day }}
            </span>
          </div>

          <!-- Days -->
          <div class="grid grid-cols-7 gap-1">
            <button
              type="button"
              v-for="day in calendar.days"
              :key="day.date.toString()"
              @click.stop="handleDateClick(day.date)"
              :aria-label="format(day.date, 'EEEE d MMMM yyyy', { locale: fr })"
              :disabled="day.isDisabled"
              :class="[
                'h-9 w-9 rounded-full flex items-center justify-center text-sm transition relative',
                !day.isCurrentMonth ? 'invisible' : '',
                day.isDisabled ? 'text-gray-300 cursor-not-allowed' : 'hover:bg-green-50 cursor-pointer text-gray-700',
                isSelected(day.date) ? 'bg-green-600 text-white hover:bg-green-700 font-bold shadow-sm z-10' : '',
                isInRange(day.date) ? 'bg-green-100 text-green-800 rounded-none w-full -mx-0.5' : '',
                day.isToday && !isSelected(day.date) ? 'border border-green-600 font-semibold text-green-600' : ''
              ]"
            >
              {{ day.date.getDate() }} 
            </button>
          </div>
        </div>
      </main>

      <!-- Footer Actions -->
      <footer class="flex justify-between items-center mt-6 pt-4 border-t border-gray-100">
        <button type="button" @click="clearPicker" class="px-4 py-2 text-sm font-medium text-red-500 hover:text-red-700 transition">
          Effacer
        </button>
        <div class="flex gap-2">
            <button type="button" @click="cancelSelection" class="px-4 py-2 text-sm font-medium text-gray-600 hover:text-gray-800 transition">
            Annuler
            </button>
            <button type="button" @click="validateSelection" class="px-4 py-2 text-sm font-medium bg-green-600 text-white rounded-md hover:bg-green-700 transition shadow-sm">
            Valider
            </button>
        </div>
      </footer>
    </div>

  </div>
</template>
