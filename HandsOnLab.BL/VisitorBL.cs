using AutoMapper;
using HandsOnLab.BL.DTO;
using HandsOnLab.BO.Models;
using HandsOnLab.DAL;
using System;

namespace HandsOnLab.BL
{
    public class VisitorBL : IVisitorBL
    {
        private readonly IVisitor _visitorDAL;
        private readonly IMapper _mapper;

        public VisitorBL(IVisitor visitorDAL, IMapper mapper)
        {
            _visitorDAL = visitorDAL;
            _mapper = mapper;
        }

        public IEnumerable<VisitorDTO> GetAll()
        {
            var data = _visitorDAL.GetAll();
            return _mapper.Map<IEnumerable<VisitorDTO>>(data);
        }

        public VisitorDTO GetById(int id)
        {
            var data = _visitorDAL.GetById(id);
            return _mapper.Map<VisitorDTO>(data);
        }

        public VisitorDTO Create(VisitorInsertDTO visitorDTO)
        {
            var entity = _mapper.Map<Visitor>(visitorDTO);
            var result = _visitorDAL.Create(entity);
            return _mapper.Map<VisitorDTO>(result);
        }


        //public VisitorDTO RegisterVisitor(VisitorInsertDTO visitorInsertDTO)
        //{
        //    var visitor = _mapper.Map<Visitor>(visitorInsertDTO);
        //    visitor.CreatedDate = DateTime.Now;
        //    var addedVisitor = _visitorDAL.Create(visitor);
        //    return _mapper.Map<VisitorDTO>(addedVisitor);
        //}
    }
}
