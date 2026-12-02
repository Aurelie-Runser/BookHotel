using BookHotelApi.Models;
using BookHotelApi.Repository.Interface;
using BookHotelApi.DTOs;
using System.ComponentModel.DataAnnotations;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;

namespace BookHotelApi.Services
{
    public class RoomService
    {
        private readonly IRoomRepo _roomRepo;
        private readonly IMemoryCache _cache;
        private readonly ILogger<RoomService> _logger;

        private const string CacheKeyRoomsList = "rooms_list";
        private const string CacheKeyAvailableRooms = "rooms_available";
        private static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(5);

        public RoomService(IRoomRepo roomRepo, IMemoryCache cache, ILogger<RoomService> logger)
        {
            _roomRepo = roomRepo;
            _cache = cache;
            _logger = logger;
        }

        public List<RoomDto>? GetRooms()
        {
            _logger.LogInformation("BH: Tentative récupération de l'ensemble des chambres");

            return _cache.GetOrCreate(CacheKeyRoomsList, entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = CacheDuration;
                var rooms = _roomRepo.GetRooms();
                if (rooms == null)
                {
                    _logger.LogWarning("BH: Aucune chambre trouvée");
                    return null;
                }
                var result = rooms.Select(RoomMapper.ToRoomDto).ToList();
                _logger.LogInformation("BH: Récupération des chambres réussie avec succès ({Count})", result.Count);
                return result;
            });
        }

        public RoomDto? GetRoomById(int roomId)
        {
            _logger.LogInformation("BH: Tentative récupération de la chambre {RoomId}", roomId);
            var cacheKey = $"room_{roomId}";
            
            return _cache.GetOrCreate(cacheKey, entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = CacheDuration;
                var room = _roomRepo.GetRoomById(roomId);
                if (room == null)
                {
                    _logger.LogWarning("BH: Chambre introuvable {RoomId}", roomId);
                    return null;
                }
                var result = RoomMapper.ToRoomDto(room);
                _logger.LogInformation("BH: Récupération chambre réussie avec succès {RoomId}", roomId);
                return result;
            });
        }

        public List<RoomReceiveDto>? GetAvailableRooms()
        {
            _logger.LogInformation("BH: Tentative récupération des chambres disponibles");

            return _cache.GetOrCreate(CacheKeyAvailableRooms, entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = CacheDuration;
                var rooms = _roomRepo.GetAvailableRooms();
                if (rooms == null)
                {
                    _logger.LogWarning("BH: Aucune chambre disponible trouvée");
                    return null;
                }
                var result = rooms.Select(RoomMapper.ToRoomReceiveDto).ToList();
                _logger.LogInformation("BH: Récupération des chambres disponibles réussie avec succès ({Count})", result.Count);
                return result;
            });
        }

        public RoomReceiveDto? GetAvailableRoomById(int roomId)
        {
            _logger.LogInformation("BH: Tentative récupération de la chambre disponible {RoomId}", roomId);
            var cacheKey = $"room_available_{roomId}";
            return _cache.GetOrCreate(cacheKey, entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = CacheDuration;
                var room = _roomRepo.GetAvailableRoomById(roomId);
                if (room == null)
                {
                    _logger.LogWarning("BH: Chambre disponible introuvable {RoomId}", roomId);
                    return null;
                }
                var result = RoomMapper.ToRoomReceiveDto(room);
                _logger.LogInformation("BH: Récupération chambre disponible réussie avec succès {RoomId}", roomId);
                return result;
            });
        }

        public int AddRoom(RoomCreateDto roomAdd)
        {
            _logger.LogInformation("BH: Tentative création chambre {RoomName}", roomAdd.RoomName);

            try
            {
                if (_roomRepo.IsSameNameExists(roomAdd.RoomName))
                {
                    _logger.LogWarning("BH: Chambre déjà existante lors de la création {RoomName}", roomAdd.RoomName);
                    throw new ValidationException("Une chambre avec ce nom existe déjà.");
                }

                var room = RoomMapper.ToRoomEntity(roomAdd);

                var id = _roomRepo.AddRoom(room);
                InvalidateRoomCaches();
                _logger.LogInformation("BH: Chambre créée avec succès {RoomId}", id);
                return id;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "BH: Erreur lors de la création de la chambre {RoomName}", roomAdd.RoomName);
                throw new InvalidOperationException("Une erreur a été rencontrée lors de la création de la chambre.", ex);
            }
        }

        public void UpdateRoom(int roomId, RoomUpdateDto roomUpdate)
        {
            _logger.LogInformation("BH: Tentative mise à jour chambre {RoomId}", roomId);

            try
            {
                var room = _roomRepo.GetRoomById(roomId);
                if (room == null)
                {
                    _logger.LogWarning("BH: Chambre introuvable {RoomId}", roomId);
                    throw new KeyNotFoundException("La chambre n'existe pas.");
                }

                if (_roomRepo.IsSameNameExists(roomUpdate.RoomName, roomId))
                {
                    _logger.LogWarning("BH: Chambre déjà existante lors de la mise à jour {RoomName} {RoomId}", roomUpdate.RoomName, roomId);
                    throw new ValidationException("Une chambre avec ce nom existe déjà.");
                }

                RoomMapper.UpdateRoomEntity(room, roomUpdate);
                _roomRepo.UpdateRoom(room);
                InvalidateRoomCaches(roomId);
                _logger.LogInformation("BH: Mise à jour chambre réussie avec succès {RoomId}", roomId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "BH: Erreur lors de la mise à jour de la chambre {RoomId}", roomId);
                throw new InvalidOperationException("Une erreur a été rencontrée lors de la mise à jour de la chambre.", ex);
            }
        }

        public void DeleteRoom(int roomId)
        {
            _logger.LogInformation("BH: Tentative suppression chambre {RoomId}", roomId);

            try
            {
                var room = _roomRepo.GetRoomById(roomId);
                if (room == null)
                {
                    _logger.LogWarning("BH: Chambre introuvable {RoomId}", roomId);
                    throw new KeyNotFoundException("La chambre n'existe pas.");
                }

                _roomRepo.DeleteRoom(room);
                InvalidateRoomCaches(roomId);
                _logger.LogInformation("BH: Suppression chambre réussie avec succès {RoomId}", roomId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "BH: Erreur lors de la suppression de la chambre {RoomId}", roomId);
                throw new InvalidOperationException("Une erreur a été rencontrée lors de la suppression de la chambre.", ex);
            }
        }

        private void InvalidateRoomCaches(int? roomId = null)
        {
            _logger.LogInformation("BH: Invalidation des caches des chambres{RoomSuffix}", roomId.HasValue ? $" pour room {roomId}" : string.Empty);
            _cache.Remove(CacheKeyRoomsList);
            _cache.Remove(CacheKeyAvailableRooms);
            if (roomId.HasValue)
            {
                _cache.Remove($"room_{roomId}");
                _cache.Remove($"room_available_{roomId}");
            }
        }
    }
}
