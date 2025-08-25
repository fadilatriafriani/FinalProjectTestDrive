using HandsOnLab.BL.DTO;

namespace HandsOnLab.BL
{
    public interface IVisitorBL
    {
        IEnumerable<VisitorDTO> GetAll();
        VisitorDTO GetById(int id);
        VisitorDTO Create(VisitorInsertDTO visitorDTO);

    }
}
