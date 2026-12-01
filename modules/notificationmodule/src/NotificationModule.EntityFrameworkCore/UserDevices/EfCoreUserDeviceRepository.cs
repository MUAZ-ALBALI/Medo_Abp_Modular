using BaseModule;
using NotificationModule.EntityFrameworkCore;
using System;
using Volo.Abp.EntityFrameworkCore;

namespace NotificationModule.UserDevices;

public class EfCoreUserDeviceRepository : BaseModuleEfCoreRepository<INotificationModuleDbContext, UserDevice, Guid>, IUserDeviceRepository
{
    public EfCoreUserDeviceRepository(IDbContextProvider<INotificationModuleDbContext> dbContextProvider) : base(dbContextProvider)
    {
    }

}
