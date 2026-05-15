<script setup lang="ts">
import { onMounted, ref, watch } from 'vue';
import L from 'leaflet';
import 'leaflet/dist/leaflet.css';

import markerIcon2x from 'leaflet/dist/images/marker-icon-2x.png';
import markerIcon from 'leaflet/dist/images/marker-icon.png';
import markerShadow from 'leaflet/dist/images/marker-shadow.png';
import { roomService } from '@/domain/services/roomService';
import type { Room } from '@/domain/models/roomModels';
import { extractErrorMessage } from '@/infrastructure/utils/errorHandler';

const errorMessage = ref("");
const rooms = ref<Room[]>([]);
const loading = ref(false);
const filters = ref<{
  priceRange: '' | 'lte80' | '80-120' | '120-160' | '160-200' | 'gte200'
}>({
  priceRange: '',
});

let map!: L.Map;
let lastOpenMarker: L.Marker | null = null;
let markerInstances: L.Marker[] = [];
const center: [number, number] = [48.5734, 7.7521];

// Fix Leaflet's default icon path issues with bundlers
delete (L.Icon.Default.prototype as any)._getIconUrl;
L.Icon.Default.mergeOptions({
  iconRetinaUrl: markerIcon2x,
  iconUrl: markerIcon,
  shadowUrl: markerShadow,
});

const roomIcon = L.icon({
  iconUrl: '/room_marker.png',
  iconSize: [50, 83],
  iconAnchor: [25, 83],
  popupAnchor: [0, -83]
});

const loadRooms = async () => {
  loading.value = true;
  try {
    const data = await roomService.getAll(true);
    rooms.value = Array.isArray(data) ? data : [];
  } catch (error) {
    errorMessage.value = extractErrorMessage(error);
    console.error(error);
    rooms.value = [];
  } finally {
    loading.value = false;
  }
};

const applyFilters = () => {
  if (!map) return;

  markerInstances.forEach(marker => {
    map!.removeLayer(marker);
  });
  markerInstances = [];
  lastOpenMarker = null;

  const filtered = rooms.value.filter(room => {
    if (!room.roomIsOpen) return false;

    const price = room.roomPrice;
    switch (filters.value.priceRange) {
      case 'lte80':
        if (price > 80) return false;
        break;
      case '80-120':
        if (price < 80 || price > 120) return false;
        break;
      case '120-160':
        if (price < 120 || price > 160) return false;
        break;
      case '160-200':
        if (price < 160 || price > 200) return false;
        break;
      case 'gte200':
        if (price < 200) return false;
        break;
    }

    return true;
  });

  filtered.forEach((room, index) => {
    const address = randomAddress();
    const imageUrl = room.roomPictureUrl && room.roomPictureUrl.trim().length > 0
      ? `data:image/png;base64,${room.roomPictureUrl}`
      : '/room.jpg';

    const availabilityBadge = room.roomIsOpen
      ? '<span class="inline-flex items-center px-2 py-0.5 rounded-full text-[10px] font-semibold text-green-700 bg-green-100 border border-green-200">Ouvert</span>'
      : '<span class="inline-flex items-center px-2 py-0.5 rounded-full text-[10px] font-semibold text-red-700 bg-red-100 border border-red-200">Complet</span>';

    const hotelPopupContent = `
     <div class="w-full max-w-[350px] sm:max-w-[350px] rounded-lg overflow-hidden font-sans text-gray-900">
       <div class="relative">
         <img src="${imageUrl}" alt="Chambre" class="w-full h-32 sm:h-36 md:h-40 object-cover">
         <div class="absolute inset-0 bg-gradient-to-b from-transparent to-black/85 pointer-events-none">
          <div class="w-full h-full flex flex-col justify-end gap-2 pointer-events-auto">
            <div class="text-white p-3 pointer-events-auto">
              <h3 class="text-lg font-bold m-0">${room.roomName}</h3>
              <div class="flex items-center gap-4 text-xs mt-1">
                <div class="flex items-center gap-1">
                  <svg xmlns="http://www.w3.org/2000/svg" width="32" height="32" class="w-4 h-4" viewBox="0 0 24 24"><!-- Icon from Material Symbols by Google - https://github.com/google/material-design-icons/blob/master/LICENSE --><path fill="currentColor" d="M2 19v-6q0-.675.275-1.225T3 10.8V8q0-1.25.875-2.125T6 5h4q.575 0 1.075.213T12 5.8q.425-.375.925-.587T14 5h4q1.25 0 2.125.875T21 8v2.8q.45.425.725.975T22 13v6h-2v-2H4v2zm11-9h6V8q0-.425-.288-.712T18 7h-4q-.425 0-.712.288T13 8zm-8 0h6V8q0-.425-.288-.712T10 7H6q-.425 0-.712.288T5 8zm-1 5h16v-2q0-.425-.288-.712T19 12H5q-.425 0-.712.288T4 13zm16 0H4z"/></svg>
                  <span>${room.roomCapacity}</span>
                </div>
                <div class="flex items-center gap-1">
                  <svg xmlns="http://www.w3.org/2000/svg" width="32" height="32" class="w-4 h-4 text-yellow-500" viewBox="0 0 24 24"><path fill="currentColor" d="M7.625 6.4L12 .725L16.375 6.4l6.85 2.3l-4.325 6.125l.175 6.825L12 19.675L4.925 21.65L5.1 14.8L.8 8.7z"/></svg>
                  <span>${room.roomStar}</span>
                </div>
              </div>
            </div>
          </div>
         </div>
       </div>
       <div class="bg-white p-3 space-y-2">
         <div class="flex items-baseline justify-between">
           <div class="flex items-baseline">
             <span class="text-3xl font-extrabold text-gray-900">${room.roomPrice}</span>
             <span class="text-xs text-gray-500">€ / nuit</span>
           </div>
           ${availabilityBadge}
         </div>
         <div class="flex items-center gap-1 text-sm text-gray-700 font-medium">
          <svg xmlns="http://www.w3.org/2000/svg" width="32" height="32" class="w-4 h-4 shrink-0" viewBox="0 0 24 24"><!-- Icon from Material Symbols by Google - https://github.com/google/material-design-icons/blob/master/LICENSE --><path fill="currentColor" d="M12 12q.825 0 1.413-.587T14 10t-.587-1.412T12 8t-1.412.588T10 10t.588 1.413T12 12m0 7.35q3.05-2.8 4.525-5.087T18 10.2q0-2.725-1.737-4.462T12 4T7.738 5.738T6 10.2q0 1.775 1.475 4.063T12 19.35M12 22q-4.025-3.425-6.012-6.362T4 10.2q0-3.75 2.413-5.975T12 2t5.588 2.225T20 10.2q0 2.5-1.987 5.438T12 22m0-12"/></svg>
          ${address}
        </div>
        <a href=${`/bookings/${room.roomId}`} class="block text-center w-full bg-blue-600 hover:bg-blue-700 text-sm font-semibold px-3 py-2 rounded no-underline" style="color: #fff;">Réserver</a>
       </div>
     </div>
   `;

    const [lat, lng] = randomLatLng(center);
    const marker = L.marker([lat, lng], { icon: roomIcon }).addTo(map)
      .bindPopup(hotelPopupContent, {
        maxWidth: 350,
        className: 'custom-popup'
      });

    markerInstances.push(marker);

    if (index === 0) {
      marker.openPopup();
      lastOpenMarker = marker;
    }

    marker.on('click', () => {
      if (lastOpenMarker && lastOpenMarker !== marker) {
        lastOpenMarker.closePopup();
      }
      marker.openPopup();
      lastOpenMarker = marker;
    });
  });
};

const resetFilters = () => {
  filters.value = {
    priceRange: '',
  };
};

const randomLatLng = (center: [number, number]) => {
  // eslint-disable-next-line sonarjs/pseudo-random
  const latOffset = (Math.random() - 0.5) * 0.04; // ~ +/- 0.02°
  // eslint-disable-next-line sonarjs/pseudo-random
  const lngOffset = (Math.random() - 0.5) * 0.06; // ~ +/- 0.03°
  return [center[0] + latOffset, center[1] + lngOffset] as [number, number];
};
const randomAddress = () => {
  const streets = [
    "Rue des Orfèvres",
    "Grand'Rue",
    "Rue du Dôme",
    "Rue des Juifs",
    "Rue des Hallebardes",
    "Rue Thomann",
    "Rue du Vieux-Marché-aux-Poissons",
    "Quai des Bateliers",
    "Rue de la Nuée-Bleue",
    "Place Kléber",
    "Rue des Francs-Bourgeois",
    "Rue Saint-Marc",
    "Rue de la Mésange",
    "Rue des Bouchers",
    "Rue du Fossé-des-Tanneurs"
  ];
  // eslint-disable-next-line sonarjs/pseudo-random
  const num = Math.floor(Math.random() * 98) + 1; // 1..99
  // eslint-disable-next-line sonarjs/pseudo-random
  const postal = ["67000", "67100", "67200"][Math.floor(Math.random() * 3)];
  // eslint-disable-next-line sonarjs/pseudo-random
  const street = streets[Math.floor(Math.random() * streets.length)];
  return `${num} ${street}, ${postal} Strasbourg`;
};

onMounted(async () => {
  map = L.map('map').setView(center, 13);

  L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {
    maxZoom: 19,
    attribution: '&copy; <a href="https://www.openstreetmap.org/copyright">OpenStreetMap</a> contributors'
  }).addTo(map);

  await loadRooms();
  applyFilters();
});

watch(filters, () => {
  applyFilters();
}, { deep: true });
</script>

<template>
  <main class="home-main relative">
    <div class="mt-4 mb-8 flex flex-col gap-4 md:flex-row md:items-end md:justify-between">
      <div>
        <h1 class="text-3xl font-bold">Trouvez la chambre idéale</h1>
        <p class="text-sm text-gray-500 mt-2 max-w-[650px] italic">
          Chez nous, vous trouverez une sélection de chambres confortables et bien équipées pour votre séjour.
          Que vous soyez un couple, ou tout seul, nous avons une chambre adaptée à vos besoins.
        </p>
      </div>

      <div class="flex flex-wrap items-center gap-2">
        <select
          v-model="filters.priceRange"
          class="px-3 py-2 text-xs border text-gray-500 border-gray-200 rounded-lg bg-white/90 focus:outline-none focus:ring-2 focus:ring-blue-500"
        >
          <option value="">Tous les prix</option>
          <option value="lte80"><= 80€</option>
          <option value="80-120">Entre 80€ et 120€</option>
          <option value="120-160">Entre 120€ et 160€</option>
          <option value="160-200">Entre 160€ et 200€</option>
          <option value="gte200">>= 200€</option>
        </select>
        <button
          type="button"
          @click="resetFilters"
          class="px-3 py-2 text-xs font-medium text-blue-700 bg-blue-50 border border-blue-100 rounded-lg hover:bg-blue-100"
        >
          Réinitialiser
        </button>
      </div>
    </div>

    <div id="map" style="height: 550px;" class="relative rounded-lg z-40"></div>

    <div class="flex flex-col items-end gap-1 absolute z-50 bottom-4 right-4">
      <span class="px-2.5 py-1 rounded-full bg-white/95 border border-white/80 text-[11px] font-medium text-slate-700 shadow-sm">
        La Doc
      </span>
      <a
        href="https://documentation-bookhotel.vercel.app/"
        target="_blank"
        rel="noopener noreferrer"
        class="flex items-center justify-center w-11 h-11 rounded-full bg-blue-600 border border-white/70 shadow-lg shadow-blue-950/10 text-white hover:bg-blue-500 transition-colors"
        aria-label="Documentation utilisateur : Guide pour savoir comment utiliser ce site."
      >
        <svg aria-hidden="true" xmlns="http://www.w3.org/2000/svg" width="26" height="26" viewBox="0 0 24 24">
          <path fill="currentColor" d="M12 20q-1.2-.95-2.6-1.475T6.5 18q-1.05 0-2.062.275T2.5 19.05q-.525.275-1.012-.025T1 18.15V6.1q0-.275.138-.525T1.55 5.2q1.15-.6 2.4-.9T6.5 4q1.85 0 3.15.425t2.8 1.3q.275.15.413.35T13 6.6v10.45q1.1-.525 2.213-.788T17.5 16q.9 0 1.763.15T21 16.6V4.575q.375.125.738.275t.712.35q.275.125.413.375T23 6.1v12.05q0 .575-.488.875t-1.012.025q-.925-.5-1.937-.775T17.5 18q-1.5 0-2.9.525T12 20m3.5-6V3l3-1v11z"/>
        </svg>
      </a>
    </div>
  </main>
</template>

<style>
.home-main {
  margin-top: 0;
}

@media (max-width: 500px) {
  .home-main {
    margin-top: 2rem;
  }
}

.custom-popup .leaflet-popup-content-wrapper {
  padding: 0;
  overflow: hidden;
  border-radius: 0.5rem;
  box-shadow: 0 10px 15px -3px rgba(0, 0, 0, 0.1), 0 4px 6px -2px rgba(0, 0, 0, 0.05);
}

.custom-popup .leaflet-popup-content {
  margin: 0;
  padding: 0;
  width: min(92vw, 350px) !important;
}

.custom-popup .leaflet-popup-tip {
  background: white;
}

.custom-popup a.leaflet-popup-close-button {
  color: white;
  font-size: 1.5rem;
  top: 8px;
  right: 8px;
  text-shadow: 0 1px 2px rgba(0, 0, 0, 0.3);
}

.custom-popup a.leaflet-popup-close-button:hover {
  color: #f3f4f6;
}

.custom-popup .room-card {
  font-family: ui-sans-serif, system-ui, -apple-system, Segoe UI, Roboto, Helvetica, Arial, "Apple Color Emoji", "Segoe UI Emoji";
  color: #111827;
  border-radius: 0.5rem;
  overflow: hidden;
}

.custom-popup .image-wrap {
  position: relative;
}

.custom-popup .room-img {
  width: 100%;
  height: 140px;
  object-fit: cover;
  display: block;
}

.custom-popup .overlay {
  position: absolute;
  inset: 0;
  background: linear-gradient(to bottom, rgba(0, 0, 0, 0) 30%, rgba(0, 0, 0, 0.85) 100%);
  display: flex;
  flex-direction: column;
  justify-content: flex-end;
  pointer-events: none;
}

.custom-popup .overlay-top {
  position: absolute;
  top: 8px;
  left: 8px;
  right: 8px;
  display: flex;
  justify-content: flex-start;
  gap: 8px;
}

.custom-popup .badge {
  font-size: 12px;
  font-weight: 600;
  padding: 4px 8px;
  border-radius: 9999px;
  background: rgba(255, 255, 255, 0.2);
  color: #fff;
  backdrop-filter: saturate(180%) blur(6px);
  border: 1px solid rgba(255, 255, 255, 0.35);
  pointer-events: auto;
}

.custom-popup .badge-open {
  background: rgba(16, 185, 129, 0.3);
  border-color: rgba(16, 185, 129, 0.6);
}

.custom-popup .badge-closed {
  background: rgba(239, 68, 68, 0.3);
  border-color: rgba(239, 68, 68, 0.6);
}

.custom-popup .overlay-content {
  color: #fff;
  padding: 12px;
  pointer-events: auto;
}

.custom-popup .name {
  margin: 0;
  font-size: 16px;
  font-weight: 700;
}

.custom-popup .desc {
  margin: 4px 0 8px 0;
  font-size: 13px;
  color: #e5e7eb;
}

.custom-popup .meta {
  display: flex;
  justify-content: space-between;
  font-size: 12px;
  color: #f9fafb;
}

.custom-popup .meta-item {
  display: flex;
  align-items: center;
  gap: 4px;
}



.custom-popup .info {
  padding: 12px;
  background: #fff;
}

.custom-popup .address {
  font-size: 12px;
  color: #6b7280;
  margin-bottom: 8px;
}

.custom-popup .price-cta {
  display: flex;
  align-items: center;
  justify-content: space-between;
}

.custom-popup .price {
  font-weight: 700;
  color: #111827;
  font-size: 14px;
}

.custom-popup .cta {
  background: #2563eb;
  color: #fff;
  font-size: 13px;
  font-weight: 600;
  padding: 8px 12px;
  border-radius: 0.375rem;
  text-decoration: none;
}

.custom-popup .cta:hover {
  background: #1d4ed8;
}
</style>
