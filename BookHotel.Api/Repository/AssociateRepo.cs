using BookHotelApi.Data;
using BookHotelApi.Models;

namespace BookHotelApi.Repository
{
    public class AssociateRepo
    {
        private readonly BookHotelApiContext _context;

        public AssociateRepo(BookHotelApiContext context)
        {
            _context = context;
        }


        public void AddAssociate(List<Associate> associates)
        {
            try
            {
                _context.Associates.AddRange(associates);
                _context.SaveChanges();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Une erreur a été rencontrée lors de l'association des extras lors de la création de la réservation.", ex);
            }
        }

        // public void UpdateExtra(Extra extra)
        // {
        //     try
        //     {
        //         _context.Extras.Update(extra);
        //         _context.SaveChanges();
        //     }
        //     catch (Exception ex)
        //     {
        //         throw new InvalidOperationException("Une erreur a été rencontrée lors de la mise à jour de l'extra.", ex);
        //     }
        // }

        // public void UpdateExtras(List<Extra> extras)
        // {
        //     try
        //     {
        //         _context.Extras.UpdateRange(extras);
        //         _context.SaveChanges();
        //     }
        //     catch (Exception ex)
        //     {
        //         throw new InvalidOperationException("Une erreur a été rencontrée lors de la mise à jour des extras.", ex);
        //     }
        // }

        // public void DeleteExtra(Extra extra)
        // {
        //     try
        //     {
        //         _context.Extras.Remove(extra);
        //         _context.SaveChanges();
        //     }
        //     catch (Exception ex)
        //     {
        //         throw new InvalidOperationException("Une erreur a été rencontrée lors de la suppression de l'extra.", ex);
        //     }
        // }

    }
}

