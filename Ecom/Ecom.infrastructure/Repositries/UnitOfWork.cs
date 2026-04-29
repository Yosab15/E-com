using AutoMapper;
using Ecom.core.Entites;
using Ecom.core.Interfaces;
using Ecom.core.Services;
using Ecom.infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Caching.Memory;
//using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecom.infrastructure.Repositries
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;
        private readonly IMapper  _mapper;
        private readonly IImageManagementService _imageManagementService;
        //// قبل
        //private readonly IConnectionMultiplexer redis;

        private readonly IMemoryCache _cache;
        private readonly UserManager<AppUser> userManager;
        private readonly IEmailService emailService;
        private readonly SignInManager<AppUser> signInManager;
        private readonly IGenerateToken token;

        public ICategoryRepositry CategoryRepositry { get; }

        public IPhotoRepositry PhotoRepositry { get; }

        public IProductReposiry ProductReposiry { get; }

        public ICustomerBasketRepositry CustomerBasket { get; }

        public IAuth Auth { get; }

        //public UnitOfWork(AppDbContext context, IMapper mapper, IImageManagementService imageManagementService,
        //    IConnectionMultiplexer redis, UserManager<AppUser> userManager, IEmailService emailService, SignInManager<AppUser> signInManager, IGenerateToken token)
        //{
        //    _context = context;
        //    _mapper = mapper;
        //    _imageManagementService = imageManagementService;
        //    this.redis = redis;
        //    this.userManager = userManager;
        //    this.emailService = emailService;
        //    this.signInManager = signInManager;
        //    this.token = token;
        //    CategoryRepositry = new CategoryRepositry(_context);
        //    PhotoRepositry = new PhotoRepositry(_context);
        //    ProductReposiry = new ProductReposiry(_context, _mapper, _imageManagementService);
        //    CustomerBasket = new CustomerBasketRepositry(redis);
        //    Auth = new AuthRepositry(userManager, emailService, signInManager, token, context);

        //}
        public UnitOfWork(AppDbContext context, IMapper mapper, IImageManagementService imageManagementService,
    IMemoryCache cache, UserManager<AppUser> userManager, IEmailService emailService,
    SignInManager<AppUser> signInManager, IGenerateToken token)
        {
            _context = context;
            _mapper = mapper;
            _imageManagementService = imageManagementService;
            _cache = cache;
            this.userManager = userManager;
            this.emailService = emailService;
            this.signInManager = signInManager;
            this.token = token;
            CategoryRepositry = new CategoryRepositry(_context);
            PhotoRepositry = new PhotoRepositry(_context);
            ProductReposiry = new ProductReposiry(_context, _mapper, _imageManagementService);
            CustomerBasket = new CustomerBasketRepositry(_cache);
            Auth = new AuthRepositry(userManager, emailService, signInManager, token, context);
        }
    }

}
