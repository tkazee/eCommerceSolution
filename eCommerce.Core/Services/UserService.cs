using AutoMapper;
using eCommerce.Core.DTO;
using eCommerce.Core.Entities;
using eCommerce.Core.RepositoryContracts;
using eCommerce.Core.ServiceContracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eCommerce.Core.Services
{
    internal class UserService : IUserService
    {
        private readonly IUsersRepository _userRepository;
        private readonly IMapper _mapper;

        public UserService(IUsersRepository userRepository, IMapper mapper)
        {
            _userRepository = userRepository;
            _mapper = mapper;
        }
        public async Task<AuthenticationResponse?> Login(LogginRequest logginRequest)
        {
            ApplicationUser? user = await _userRepository.GetUserByEmailAndPassword(logginRequest.Email, logginRequest.Password);
            if (user == null)
            {
                return null;
            }
            //return new AuthenticationResponse
            //(
            //     user.UserId,
            //    user.Email,
            //   user.PersonName,
            //   user.Gender,
            //  "token",
            //  Success: true

            //);
            //_mapper.Map<destination>(source)
            return _mapper.Map<AuthenticationResponse>(user) with { Success=true, Token="token"};
        }

        public async Task<AuthenticationResponse?> Register(RegisterRequests registrationRequest)
        {
            //Create  new ApplicationUser object from RegisterRequest
            //ApplicationUser user = new ApplicationUser
            //{
            //    UserId = Guid.NewGuid(),
            //    Email = registrationRequest.Email,
            //    Password = registrationRequest.Password,
            //    PersonName = registrationRequest.PersonName,
            //    Gender = registrationRequest.Gender.ToString(),

            //};
            ApplicationUser user = _mapper.Map<ApplicationUser>(registrationRequest);

            ApplicationUser? RegisteredUser = await _userRepository.GetUserByEmailAsync(user);
            if(RegisteredUser == null)
            {
                return null;
            }
            //Return success response
            //return new AuthenticationResponse
            //(
            //    RegisteredUser.UserId,
            //    RegisteredUser.Email,
            //    RegisteredUser.PersonName,
            //    RegisteredUser.Gender,
            //    "token",
            //    Success: true);
            return _mapper.Map<AuthenticationResponse>(user) with { Success = true, Token = "token" };
        }
    }
}
