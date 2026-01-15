using AutoMapper;
using Domain.Entities;
using Service.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Service
{
    public class UserProfile:Profile
    {
        public UserProfile() {
            CreateMap<User, GetUserDTO>();
        }
    }
}
