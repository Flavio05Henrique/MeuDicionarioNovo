using AutoMapper;
using Azure;
using BaseApi.Core.Messaging;
using BaseApi.Infra.Data;
using FluentValidation;
using MeuDicionarioNovo.Infra.Data.Entities;
using Microsoft.EntityFrameworkCore;
using System.Net;

namespace MeuDicionarioNovo.Features.WordController
{
    public class AddWord
    {
        public class Command : BaseRequest<Result<Response>>
        {
            public string Word { get; set; }
            public string Definition { get; set; }
            public string[] Tags { get; set; }

            public override bool IsValid()
            {
                ValidationResult = new CommandValidator().Validate(this);
                return ValidationResult.IsValid;
            }
        }

        public class  CommandValidator : AbstractValidator<Command>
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
            public Handler(ApplicationDbContex dbContex, IMapper mapper)
            {
               _dbContext = dbContex;
               _mapper = mapper;
            }
            public override async Task<Result<Response>> Handle(Command request, CancellationToken cancellationToken)
            {
                if(!request.IsValid())
                {
                    AddErros(request.ValidationResult);
                    return Error<Response>();
                }

                var hasWord = await _dbContext.Words.AnyAsync(w => w.Base == request.Word, cancellationToken);

                if (hasWord)
                {
                    AddErro("A palavra já existe.");
                    return Error<Response>(HttpStatusCode.Conflict);
                }

                var newWord = _mapper.Map<Word>(request);
                newWord.Date = DateTimeOffset.Now;

                await _dbContext.Words.AddAsync(newWord, cancellationToken);
                await _dbContext.SaveChangesAsync(cancellationToken);

                var response = _mapper.Map<Response>(newWord);
                return Success(response);
            }

            protected static string WordFormated(string word)
            {
                word = word.ToLower();
                word = char.ToUpper(word[0]) + word.Substring(1);

                return word;
            }

            public class MappingProfile : Profile
            {
                public MappingProfile()
                {
                    CreateMap<Command, Word>()
                        .ForMember(w => w.Base, opt => opt.MapFrom(c => WordFormated(c.Word)));
                    CreateMap<Word, Response>()
                        .ForMember(r => r.Word, opt => opt.MapFrom(W => W.Base));
                }
            }
        }
    }
}
