using Bogus;
using Techsyslog.Application.Abstractions;
using Techsyslog.Application.Addresses.GetAddressByCep;
using Techsyslog.Application.Addresses.ValidateDeliveryAddress;
using Techsyslog.Application.Auth.Login;
using Techsyslog.Application.Auth.RegisterUser;
using Techsyslog.Application.Dtos;
using Techsyslog.Application.Notifications.MarkAsRead;
using Techsyslog.Application.Orders.CreateOrder;
using Techsyslog.Application.Orders.GetOrderById;
using Techsyslog.Application.Orders.ListOrdersForDeliverySelect;
using Techsyslog.Application.Orders.RegisterDelivery;
using Techsyslog.Application.Orders.RejectOrder;
using Techsyslog.Application.Orders.SearchOrders;
using Techsyslog.Application.Orders.StartAttendance;
using Techsyslog.Application.Orders.UpdateOrder;
using Techsyslog.Application.Products.CreateProduct;
using Techsyslog.Application.Products.GetProductById;
using Techsyslog.Application.Products.SearchProducts;
using Techsyslog.Application.Products.UpdateProduct;
using Techsyslog.Application.Dashboard.GetDashboardSummary;
using Techsyslog.Application.Notifications.GetNotifications;
using Techsyslog.Domain.Entities;
using Techsyslog.Domain.Enums;
using Techsyslog.Domain.Orders;
using Techsyslog.Domain.ValueObjects;

namespace Techsyslog.Test.Fakers;

public static class BogusFakers
{
    private static readonly Faker Faker = new("pt_BR");

    public static Guid NewGuid() => Guid.NewGuid();

    public static string PersonName() => Faker.Name.FullName();

    public static string Email() => Faker.Internet.Email().ToLowerInvariant();

    public static string InvalidEmail() => Faker.Random.AlphaNumeric(Faker.Random.Int(5, 12));

    public static string Password() =>
        $"{Faker.Random.AlphaNumeric(10)}A1!";

    public static string ShortPassword() =>
        Faker.Random.AlphaNumeric(Faker.Random.Int(1, 5));

    public static string WrongPassword() =>
        Faker.Random.AlphaNumeric(Faker.Random.Int(8, 16));

    public static string AccessToken() => Faker.Random.AlphaNumeric(32);

    public static string OrderNumber() => Faker.Random.AlphaNumeric(7).ToUpperInvariant();

    public static string OrderNumberRaw() => Faker.Random.AlphaNumeric(7).ToLowerInvariant();

    public static string InvalidOrderNumber() =>
        Faker.PickRandom(string.Empty, "   ", "\t", "  \t  ");

    public static string Description() => Faker.Lorem.Sentence();

    public static string WhatsAppPhoneDigits() =>
        $"55{Faker.Random.Int(11, 99):D2}9{Faker.Random.ReplaceNumbers("########")}";

    public static string WhatsAppPhoneFormatted() =>
        $"({Faker.Random.Int(11, 99):D2}) 9{Faker.Random.ReplaceNumbers("####")}-{Faker.Random.ReplaceNumbers("####")}";

    public static string InvalidWhatsAppPhone() =>
        Faker.PickRandom(
            string.Empty,
            "   ",
            "12345",
            "1187654321",
            "551187654321");

    public static string Ean() => Faker.Random.ReplaceNumbers("#############");

    public static string ProductName() => Faker.Commerce.ProductName();

    public static string SearchTerm() => Faker.Lorem.Word();

    public static string ZipCodeDigits(int length = 8) =>
        Faker.Random.ReplaceNumbers(new string('#', length));

    public static string ShortZipCodeDigits() =>
        ZipCodeDigits(Faker.Random.Int(1, 5));

    public static string ZipCodeFormatted() =>
        $"{ZipCodeDigits(5)}-{ZipCodeDigits(3)}";

    public static string ZipCodeMasked() =>
        Faker.PickRandom(
            $"{ZipCodeDigits(5)}-{ZipCodeDigits(3)}",
            $"{ZipCodeDigits(2)}.{ZipCodeDigits(3)}-{ZipCodeDigits(3)}");

    public static string StreetName() => Faker.Address.StreetName();

    public static string StreetNumber() => Faker.Random.Int(1, 9999).ToString();

    public static string Neighborhood() => Faker.Address.County();

    public static string City() => Faker.Address.City();

    public static string StateAbbr() => Faker.Address.StateAbbr();

    public static string PasswordHashPlaceholder() => Faker.Random.Hash();

    public static int Quantity(int min = 1, int max = 20) => Faker.Random.Int(min, max);

    public static int Stock(int min = 0, int max = 100) => Faker.Random.Int(min, max);

    public static decimal UnitPrice(decimal min = 1, decimal max = 500) =>
        Math.Round(Faker.Random.Decimal(min, max), 2);

    public static decimal ProductValue(decimal min = 1, decimal max = 1000) =>
        Math.Round(Faker.Random.Decimal(min, max), 2);

    public static int Skip() => Faker.Random.Int(0, 50);

    public static int Take(int min = 1, int max = 100) => Faker.Random.Int(min, max);

    public static DateTime UtcNow() => DateTime.UtcNow;

    public static DateTime PastUtc(int maxDaysAgo = 30) =>
        Faker.Date.Past(maxDaysAgo, DateTime.UtcNow).ToUniversalTime();

    public static DateTime FutureUtc(int minutesAhead = 60) =>
        DateTime.UtcNow.AddMinutes(Faker.Random.Int(10, minutesAhead));

    public static ProductStatus RandomProductStatus() =>
        Faker.PickRandom<Domain.Enums.ProductStatus>();

    public static DeliveryAddress CreateAddress() =>
        DeliveryAddress.Create(
            ZipCodeFormatted(),
            StreetName(),
            StreetNumber(),
            Neighborhood(),
            City(),
            StateAbbr());

    public static DeliveryAddressDto DeliveryAddressDto() =>
        new(
            ZipCodeFormatted(),
            StreetName(),
            StreetNumber(),
            Neighborhood(),
            City(),
            StateAbbr());

    public static OrderItem CreateOrderItem(
        Guid? productId = null,
        int? quantity = null,
        decimal? unitPrice = null)
    {
        var id = productId ?? NewGuid();
        return OrderItem.Create(
            id,
            ProductName(),
            Ean(),
            quantity ?? Quantity(),
            unitPrice ?? UnitPrice());
    }

    public static Product CreateProduct(int? stock = null) =>
        Product.Create(
            NewGuid(),
            Ean(),
            ProductName(),
            ProductValue(),
            stock ?? Stock(5, 100));

    public static Order CreateOrder(OrderStatus status = OrderStatus.Pending)
    {
        var items = new List<OrderItem> { CreateOrderItem() };
        var order = Order.Create(
            NewGuid(),
            OrderNumber(),
            PersonName(),
            WhatsAppPhone.Create(WhatsAppPhoneDigits()),
            Description(),
            CreateAddress(),
            items,
            NewGuid());

        switch (status)
        {
            case OrderStatus.InAttendance:
                order.StartAttendance();
                break;
            case OrderStatus.Finished:
                order.StartAttendance();
                order.Finish(UtcNow());
                break;
            case OrderStatus.Cancelled:
                order.Cancel();
                break;
        }

        return order;
    }

    public static Order CreateOrderWithItem(
        Product product,
        int? itemQuantity = null,
        OrderStatus status = OrderStatus.Pending)
    {
        var qty = itemQuantity ?? Quantity(1, 5);
        var item = CreateOrderItem(product.Id, qty, product.Value);
        var order = Order.Create(
            NewGuid(),
            OrderNumber(),
            PersonName(),
            WhatsAppPhone.Create(WhatsAppPhoneDigits()),
            Description(),
            CreateAddress(),
            [item],
            NewGuid());

        if (status == OrderStatus.InAttendance)
            order.StartAttendance();
        else if (status == OrderStatus.Finished)
        {
            order.StartAttendance();
            order.Finish(UtcNow());
        }
        else if (status == OrderStatus.Cancelled)
            order.Cancel();

        return order;
    }

    public static User CreateUser(string? email = null) =>
        User.Create(
            NewGuid(),
            PersonName(),
            email ?? Email(),
            PasswordHashPlaceholder());

    public static Notification CreateNotification() =>
        Notification.Create(
            NewGuid(),
            NotificationType.OrderCreated,
            Faker.Lorem.Sentence(3),
            Faker.Lorem.Sentence(),
            NewGuid(),
            OrderNumber());

    public static OrderCounts OrderCounts() =>
        new(Quantity(1, 100), Quantity(0, 50), Quantity(0, 50));

    public static OrderDeliverySelectItem OrderDeliverySelectItem() =>
        new(NewGuid(), OrderNumber(), PastUtc());

    public static CepLookupResult CepLookupResult() =>
        new(
            ZipCodeDigits(),
            StreetName(),
            Neighborhood(),
            City(),
            StateAbbr());

    public static AuthTokenDto AuthTokenDto(User user)
    {
        var token = AccessToken();
        return new AuthTokenDto(
            token,
            UtcNow().AddHours(Faker.Random.Int(1, 24)),
            new UserResponseDto(user.Id, user.Name, user.Email, user.CreatedAtUtc));
    }

    public static RegisterUserCommand RegisterUserCommand(
        string? name = null,
        string? email = null,
        string? password = null) =>
        new(name ?? PersonName(), email ?? Email(), password ?? Password());

    public static RegisterUserCommand RegisterUserCommandWithShortPassword() =>
        new(PersonName(), Email(), ShortPassword());

    public static LoginCommand LoginCommand(string? email = null, string? password = null) =>
        new(email ?? Email(), password ?? Password());

    public static LoginCommand LoginCommandWithInvalidEmail() =>
        new(InvalidEmail(), Password());

    public static CreateProductCommand CreateProductCommand(
        string? ean = null,
        string? name = null,
        decimal? value = null,
        int? stock = null) =>
        new(ean ?? Ean(), name ?? ProductName(), value ?? ProductValue(), stock ?? Stock());

    public static CreateProductCommand CreateProductCommandWithZeroValue() =>
        new(Ean(), ProductName(), 0, Stock());

    public static UpdateProductCommand UpdateProductCommand(
        Product? product = null,
        string? ean = null,
        string? name = null,
        decimal? value = null,
        int? stock = null,
        ProductStatus? status = null)
    {
        product ??= CreateProduct();
        return new(
            product.Id,
            ean ?? product.Ean,
            name ?? ProductName(),
            value ?? ProductValue(),
            stock ?? Stock(),
            status ?? product.Status);
    }

    public static UpdateProductCommand UpdateProductCommandForId(Guid productId) =>
        new(productId, Ean(), ProductName(), ProductValue(), Stock(), Domain.Enums.ProductStatus.Active);

    public static GetProductByIdQuery GetProductByIdQuery(Guid? id = null) =>
        new(id ?? NewGuid());

    public static CreateOrderCommand CreateOrderCommand(
        Guid? productId = null,
        int? quantity = null) =>
        new(
            PersonName(),
            WhatsAppPhoneDigits(),
            Description(),
            DeliveryAddressDto(),
            [new OrderItemCommand(productId ?? NewGuid(), quantity ?? Quantity())],
            NewGuid());

    public static CreateOrderCommand CreateOrderCommandEmptyItems() =>
        new(PersonName(), WhatsAppPhoneDigits(), Description(), DeliveryAddressDto(), [], NewGuid());

    public static UpdateOrderCommand UpdateOrderCommand(
        Guid? orderId = null,
        Guid? productId = null,
        int? quantity = null) =>
        new(
            orderId ?? NewGuid(),
            PersonName(),
            WhatsAppPhoneDigits(),
            Description(),
            DeliveryAddressDto(),
            [new OrderItemCommand(productId ?? NewGuid(), quantity ?? Quantity())]);

    public static RejectOrderCommand RejectOrderCommand(Guid? orderId = null) =>
        new(orderId ?? NewGuid());

    public static StartAttendanceCommand StartAttendanceCommand(Guid? orderId = null) =>
        new(orderId ?? NewGuid());

    public static RegisterDeliveryCommand RegisterDeliveryCommand(
        string? orderNumber = null,
        DateTime? deliveredAt = null) =>
        new(orderNumber ?? OrderNumber(), deliveredAt ?? UtcNow());

    public static GetOrderByIdQuery GetOrderByIdQuery(Guid? id = null) =>
        new(id ?? NewGuid());

    public static SearchOrdersQuery SearchOrdersQuery() =>
        new(Faker.Random.Bool() ? SearchTerm() : null, Skip(), Take(1, 500));

    public static ListOrdersForDeliverySelectQuery ListOrdersForDeliverySelectQuery() =>
        new(Faker.Random.Bool() ? SearchTerm() : null, Skip(), Take());

    public static SearchProductsQuery SearchProductsQuery() =>
        new(SearchTerm(), Skip(), Take(0, 500));

    public static GetDashboardSummaryQuery GetDashboardSummaryQuery(Guid? userId = null) =>
        new(userId ?? NewGuid());

    public static GetNotificationsQuery GetNotificationsQuery(Guid? userId = null) =>
        new(userId ?? NewGuid());

    public static MarkNotificationAsReadCommand MarkNotificationAsReadCommand(
        Guid? userId = null,
        Guid? notificationId = null) =>
        new(userId ?? NewGuid(), notificationId ?? NewGuid());

    public static ValidateDeliveryAddressCommand ValidateDeliveryAddressCommand()
    {
        var dto = DeliveryAddressDto();
        return new(dto.ZipCode, dto.Street, dto.Number, dto.Neighborhood, dto.City, dto.State);
    }

    public static GetAddressByCepQuery GetAddressByCepQuery(string? zipCode = null) =>
        new(zipCode ?? ZipCodeFormatted());

    public static string SampleRequestName() => Faker.Lorem.Word();

    public static string EmptySampleRequestName() =>
        Faker.PickRandom(string.Empty, "   ");

    public static string EmptyStreet() =>
        Faker.PickRandom(string.Empty, "   ", "\t");

    public static string EmptyPersonName() =>
        Faker.PickRandom(string.Empty, "   ", "\t");

    public static string EmptyDescription() =>
        Faker.PickRandom(string.Empty, "   ", "\t");
}
