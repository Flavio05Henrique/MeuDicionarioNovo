using BaseApi.Core.Controllers;
using BaseApi.Core.Paginator;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace MeuDicionarioNovo.Features.WordController
{
    [Route("/word")]
    public class WordContoller : MainController
    {
        private readonly IMediator _mediator;

        public WordContoller(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        [ProducesResponseType(typeof(AddWord.Response), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.Conflict)]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> Add(AddWord.Command command)
        {
            var result = await _mediator.Send(command);
            return CustomResponse(result);
        }

        [HttpDelete("{wordId}")]
        [ProducesResponseType((int)HttpStatusCode.NoContent)]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        public async Task<IActionResult> Remove(long wordId)
        {
            var result = await _mediator.Send(new RemoveWord.Command
            {
                WordId = wordId
            });

            return CustomResponse(result);
        }

        [HttpGet]
        [ProducesResponseType(typeof(QueryResponse<GetWords.Response>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetWords(string? search, string? orderBy, int? page, int? pageSize, OrderDirection direction = OrderDirection.ASC)
        {
            var result = await _mediator.Send(new GetWords.Command
            {
                Word = search,
                Direction = direction,
                OrderBy = orderBy,
                Page = page,
                PageSize = pageSize
            });

            return CustomResponse(result);
        }

        [HttpPut]
        [ProducesResponseType(typeof(UpdateWord.Response), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.Conflict)]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        public async Task<IActionResult> UpdateWord(UpdateWord.Command command)
        {
            var result = await _mediator.Send(command);
            return CustomResponse(result);
        }
    }
}
