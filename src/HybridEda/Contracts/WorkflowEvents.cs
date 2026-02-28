using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contracts;

public sealed record PaymentCapturedEvent(string OrderId, string PaymentId, DateTimeOffset CapturedAtUtc);
public sealed record PaymentFailedEvent(string OrderId, string Reason, DateTimeOffset FailedAtUtc);
