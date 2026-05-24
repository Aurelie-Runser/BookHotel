using BookHotelApi.Data;
using BookHotelApi.Models;
using BookHotelApi.Repository.Interface;

namespace BookHotelApi.Repository
{
    public class AssociateRepo : IAssociateRepo
    {
        private readonly BookHotelApiContext _context;

        public AssociateRepo(BookHotelApiContext context)
        {
            _context = context;
        }

        public List<Associate>? GetAssociatesByBookingId(int bookingId)
        {
            return _context.Associates
                .Where(a => a.AssociateBookingId == bookingId)
                .ToList();
        }

        public void AddAssociates(List<Associate> associates)
        {
            try
            {
                _context.Associates.AddRange(associates);
                _context.SaveChanges();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Une erreur a été rencontrée lors de l'association des extras lors de la création/modification de la réservation.", ex);
            }
        }

        public void UpdateAssociates()
        {
            _context.SaveChanges();
        }

        public void DeleteAssociates(List<Associate> associates)
        {
            try
            {
                _context.Associates.RemoveRange(associates);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Une erreur a été rencontrée lors de la suppression l'association des extras lors de la modification de la réservation.", ex);
            }
        }
    }
}

