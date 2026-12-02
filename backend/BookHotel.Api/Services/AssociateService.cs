using BookHotelApi.Models;
using BookHotelApi.Repository.Interface;
using BookHotelApi.Services.Interface;
using BookHotelApi.DTOs;
using System.ComponentModel.DataAnnotations;
using Microsoft.IdentityModel.Tokens;

namespace BookHotelApi.Services
{
    public class AssociateService : IAssociateService
    {
        private readonly ILogger<AssociateService> _logger;
        private readonly IAssociateRepo _associateRepo;
        private readonly IExtraRepo _extraRepo;

        public AssociateService(
            ILogger<AssociateService> logger,
            IAssociateRepo associateRepo,
            IExtraRepo extraRepo)
        {
            _logger = logger;
            _associateRepo = associateRepo;
            _extraRepo = extraRepo;
        }

        public void AddAssociates(List<int> extrasId, int bookingId)
        {
            try
            {
                _logger.LogInformation("BH: tentative ajout des extras pour booking {BookingId}", bookingId);

                if (!_extraRepo.IsExtrasValid(extrasId))
                {
                    _logger.LogWarning("BH: validation extras échouée pour booking {BookingId}", bookingId);
                    throw new ValidationException("Des extras n'existent pas ou plus. Veuillez choisir des extras valides.");
                }

                var associates = AssociateMapper.ToAssociateEntity(extrasId, bookingId);

                _associateRepo.AddAssociates(associates);

                _logger.LogInformation("BH: ajout des extras terminé avec succès pour booking {BookingId}", bookingId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "BH: erreur lors de l'ajout des extras booking {BookingId}", bookingId);

                throw new InvalidOperationException(
                    "Une erreur a été rencontrée lors de l'association des extras.",
                    ex
                );
            }
        }

        public void UpdateAssociates(List<int>? extrasId, int bookingId)
        {
            try
            {
                _logger.LogInformation("BH: tentative mise à jour des extras booking {BookingId}", bookingId);

                var associatesCurrent = _associateRepo.GetAssociatesByBookingId(bookingId);

                // suppression totale
                if (extrasId.IsNullOrEmpty() && !associatesCurrent.IsNullOrEmpty())
                {
                    _logger.LogInformation("BH: suppression totale des extras booking {BookingId}", bookingId);

                    _associateRepo.DeleteAssociates(associatesCurrent);

                    _logger.LogInformation("BH: suppression des extras terminée booking {BookingId}", bookingId);
                    return;
                }

                if (!_extraRepo.IsExtrasValid(extrasId))
                {
                    _logger.LogWarning("BH: extras invalides lors update booking {BookingId}", bookingId);
                    throw new ValidationException("Des extras n'existent pas ou plus. Veuillez choisir des extras valides.");
                }

                var currentExtraIds = associatesCurrent.Select(a => a.AssociateExtraId).ToList();

                var extrasToRemove = associatesCurrent
                    .Where(a => !extrasId!.Contains(a.AssociateExtraId ?? 0))
                    .ToList();

                if (extrasToRemove.Any())
                {
                    _logger.LogInformation("BH: suppression de {Count} extras booking {BookingId}",
                        extrasToRemove.Count, bookingId);

                    _associateRepo.DeleteAssociates(extrasToRemove);
                }

                var extraToAdd = extrasId!
                    .Where(id => !currentExtraIds.Contains(id))
                    .ToList();

                if (extraToAdd.Any())
                {
                    _logger.LogInformation("BH: ajout de {Count} extras booking {BookingId}",
                        extraToAdd.Count, bookingId);

                    var newExtras = AssociateMapper.ToAssociateEntity(extraToAdd, bookingId);
                    _associateRepo.AddAssociates(newExtras);
                }

                _associateRepo.UpdateAssociates();

                _logger.LogInformation("BH: mise à jour des extras terminée avec succès booking {BookingId}", bookingId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "BH: erreur lors mise à jour des extras booking {BookingId}", bookingId);

                throw new InvalidOperationException(
                    "Une erreur a été rencontrée lors de la mise à jour des extras.",
                    ex
                );
            }
        }

        // LA SUPPRESSION DES ASSOCIATES LORS DE LA SUPPRESSION D'UN BOOKING SE FAIT AUTOMATIQUEMENT VIA EF CORE
        
    }
}
