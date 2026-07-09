using BaseApi.Core.Messaging;
using BaseApi.Infra.Data;
using MediatR;
using System.Net;

namespace MeuDicionarioNovo.Features.WordController
{
    public class RemoveWord
    {
        public class Command : IRequest<Result>
        {
            public long WordId { get; set; }
        }

        public class Handler : BaseHandler<Command, Result>
        {
            private readonly ApplicationDbContex _dbContext;
            public Handler(ApplicationDbContex dbContext)
            {
                _dbContext = dbContext;
            }
            public override async Task<Result> Handle(Command request, CancellationToken cancellationToken)
            {
                var word = await _dbContext.Words.FindAsync(request.WordId);

                if (word == null)
                {
                    AddErro("Palavra não encontrada.");
                    return Error(HttpStatusCode.NotFound);
                }

                _dbContext.Words.Remove(word);
                await _dbContext.SaveChangesAsync(cancellationToken);

                return Success(HttpStatusCode.NoContent);
            }
        }
    }
}
