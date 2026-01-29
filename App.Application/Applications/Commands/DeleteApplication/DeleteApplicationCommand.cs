using ErrorOr;
using MediatR;

namespace App.Application.Applications.Commands.DeleteApplication;

public record DeleteApplicationCommand(int Id) : IRequest<ErrorOr<DeleteApplicationResult>>;
