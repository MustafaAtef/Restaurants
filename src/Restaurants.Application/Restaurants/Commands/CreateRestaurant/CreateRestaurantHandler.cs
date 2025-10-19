using System;
using AutoMapper;
using MediatR;
using Restaurants.Domain.Entities;
using Restaurants.Domain.Exceptions;
using Restaurants.Domain.RepositoryContracts;

namespace Restaurants.Application.Restaurants.Commands.CreateRestaurant;

public class CreateRestaurantHandler : IRequestHandler<CreateRestaurantCommand, int>
{
    private readonly IMapper _mapper;
    private readonly IUnitOfWork _unitOfWork;

    public CreateRestaurantHandler(IMapper mapper, IUnitOfWork unitOfWork)
    {
        this._mapper = mapper;
        this._unitOfWork = unitOfWork;
    }
    public async Task<int> Handle(CreateRestaurantCommand request, CancellationToken cancellationToken)
    {
        var restaurantExisted = await _unitOfWork.Restaurants.GetAsync(r => r.Name == request.Name);
        if (restaurantExisted != null)
        {
            throw new UniqueException("Restaurant with the same name already exists.");
        }
        var restaurantEntity = _mapper.Map<Restaurant>(request);
        _unitOfWork.Restaurants.Add(restaurantEntity);
        await _unitOfWork.SaveChangesAsync();
        return restaurantEntity.Id;
    }
}
