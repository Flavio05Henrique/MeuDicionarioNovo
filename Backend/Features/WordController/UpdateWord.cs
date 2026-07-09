using AutoMapper;
using BaseApi.Core.Messaging;
using BaseApi.Infra.Data;
using FluentValidation;
using MeuDicionarioNovo.Infra.Data.Entities;
using System.Net;

namespace MeuDicionarioNovo.Features.WordController
{
    public class UpdateWord
    {
        public class Command : BaseRequest<Result<Response>>
        {
            public long WordId { get; set; }
            public string Word { get; set; }
            public string Definition { get; set; }
            public string[] Tags { get; set; }
            public override bool IsValid()
            {
                ValidationResult = new CommandValidator().Validate(this);
                return ValidationResult.IsValid;
            }
        }

        public class CommandValidator : AbstractValidator<Command>
        {
            public CommandValidator()
            {
                RuleFor(x => x.Word)
                    .NotEmpty()
                    .WithMessage("Palavra é obrigatória.")
                    .Matches(@"^\S*$")
                    .WithMessage("A palavra não pode conter espaços.");

                RuleFor(x => x.Definition)
                    .NotEmpty()
                    .WithMessage("Definição é obrigatória.")
                    .MaximumLength(1000)
                    .WithMessage("A definição não pode exceder 1000 caracteres.");
            }
        }

        public class Response
        {
            public string Word { get; set; }
            public string Definition { get; set; }
            public string[] Tags { get; set; }
        }


        public class Handler : BaseHandler<Command, Result<Response>>
        {
            private readonly ApplicationDbContex _dbContext;
            private readonly IMapper _mapper;
            public Handler(ApplicationDbContex dbContext, IMapper mapper)
            {
                _dbContext = dbContext;
                _mapper = mapper;
            }
            public override async Task<Result<Response>> Handle(Command request, CancellationToken cancellationToken)
            {
                if(!request.IsValid())
                {
                    AddErros(request.ValidationResult);
                    return Error<Response>();
                }

                var word = await _dbContext.Words.FindAsync(request.WordId);

                if (word == null)
                {
                    AddErro("Palavra não encontrada.");
                    return Error<Response>(HttpStatusCode.NotFound);
                }

                var updatedWord = _mapper.Map(request, word);
                await _dbContext.SaveChangesAsync(cancellationToken);

                var response = _mapper.Map<Response>(updatedWord);
                return Success(response);
            }
        }

        public class MappingProfile : Profile
        {
            public MappingProfile()
            {
                CreateMap<Command, Word>()
                    .ForMember(w => w.Base, opt => opt.MapFrom(c => c.Word));
                CreateMap<Word, Response>()
                    .ForMember(r => r.Word, opt => opt.MapFrom(w => w.Base));
            }
        }
    }
}
