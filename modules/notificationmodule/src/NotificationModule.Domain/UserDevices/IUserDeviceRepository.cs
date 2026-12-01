using BaseModule;
using System;

namespace NotificationModule.UserDevices;

public interface IUserDeviceRepository : IBaseModuleRepository<UserDevice, Guid>
{
}
