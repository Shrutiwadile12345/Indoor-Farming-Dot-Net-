using System;
using System.Collections.Generic;

namespace IndoorFarmingBackend.Dtos
{
    public record AdminStatsDto(
        int TotalUsers,
        int SubscribedUsers,
        int TotalVendors,
        int SubscribedVendors,
        IEnumerable<RegistrationDataDto> UserRegistrations
    );

    public record RegistrationDataDto(
        DateTime Date,
        int Count
    );

    public record VendorRequestResponseDto(
        long Id,
        string UserName,
        string UserEmail,
        string ShopName,
        string Description,
        string ContactEmail,
        string ContactPhone,
        string Address,
        string GstNumber,
        DateTime RequestedAt,
        bool IsProcessed,
        bool IsApproved
    );
    
    public record VendorApplyRequestDto(
        string ShopName,
        string Description,
        string ContactEmail,
        string ContactPhone,
        string Address,
        string GstNumber
    );
}
