using ErrorOr;
using MediatR;
using AppEntity = App.Domain.Applications.Application;

namespace App.Application.Applications.Queries.GetApplicationById;

public record GetApplicationByIdQuery(int Id) : IRequest<ErrorOr<AppEntity>>;
