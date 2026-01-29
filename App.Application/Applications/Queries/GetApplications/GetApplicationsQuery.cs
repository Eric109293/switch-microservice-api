using ErrorOr;
using MediatR;
using AppEntity = App.Domain.Applications.Application;

namespace App.Application.Applications.Queries.GetApplications;

public record GetApplicationsQuery() : IRequest<ErrorOr<IEnumerable<AppEntity>>>;
