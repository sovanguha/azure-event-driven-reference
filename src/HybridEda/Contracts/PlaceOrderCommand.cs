using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contracts;

public sealed record PlaceOrderCommand(
string OrderId,
string CustomerId,
decimal Amount,
string Currency,
DateTimeOffset OrderCreatedAtUtc
);
