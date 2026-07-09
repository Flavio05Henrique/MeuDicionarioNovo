using AutoMapper;
using AutoMapper.QueryableExtensions;
using BaseApi.Core.Messaging;
using BaseApi.Core.Paginator;
using BaseApi.Infra.Data;
using MediatR;
using MeuDicionarioNovo.Infra.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace MeuDicionarioNovo.Features.WordController
{
    public class GetWords
    {
        public class Command : QueryParams, IRequest<Result<QueryResponse<Response>>>
        {
            public string? Word { get; set; }
        }

        public class Response
        {
            public string Word { get; set; }
            public string Definition { get; set; }
            public string[] Tags { get; set; }
        }

        public class Handler : BaseHandler<Command, Result<QueryResponse<Response>>>
        {
            private readonly ApplicationDbContex _dbContext;
            private readonly IMapper _mapper;
            public Handler(ApplicationDbContex dbContext, IMapper mapper)
            {
                _dbContext = dbContext;
                _mapper = mapper;
            }
            public override async Task<Result<QueryResponse<Response>>> Handle(Command request, CancellationToken cancellationToken)
            {
                var query = _dbContext.Words.AsQueryable();

                if (!string.IsNullOrEmpty(request.Word))
                {
                    query = query.Where(w => w.Base.ToLower() == request.Word.ToLower());
                }

                query = query.ApplyPagination(request, out var count);

                var response = await query.ProjectTo<Response>(_mapper.ConfigurationProvider).ToListAsync();

                return Success(new QueryResponse<Response>
                {
                    Items = response,
                    Count = count,
                    Page = request.Page.Value,
                    PageSize = request.PageSize
                });
            }
        }

        public class MappingProfile : Profile
        {
            public MappingProfile()
            {
                CreateMap<Word, Response>()
                    .ForMember(r => r.Word, opt => opt.MapFrom(w => w.Base));
            }
        }
    }
}
