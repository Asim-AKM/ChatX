using Application_Layer.Conversation;
using Application_Layer.Services.Implementation;
using Application_Layer.Services.Interfaces;
using ChatX.Application.Conversations;
﻿using Application_Layer.Services.Implementation;
using Application_Layer.Services.Implementation.JWT;
using Application_Layer.Services.Interfaces;
using Application_Layer.Services.Interfaces.IJWT;
using Application_Layer.Utililties;
using ChatX.Application.Validators;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.Extensions.DependencyInjection;
using ChatXWebApp.Services;

namespace Application_Layer.DI_Registration
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services) => services
            .AddFluentValidationAutoValidation()
            .AddValidatorsFromAssemblyContaining<RegisterUserValidator>()
            .AddScoped<IAuthService, AuthService>()
            .AddScoped<IUserServices, UserServices>()
            .AddScoped<IConversationService, ConversationService>()
            .AddScoped<IConversationAccessGuard, ConversationAccessGuard>()
            .AddScoped<IJWTService, JWTService>()
            .AddScoped<ImageUpload>()
           .AddScoped<ToastService>();

    }

}

