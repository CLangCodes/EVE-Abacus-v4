using System;
using System.Collections.Generic;
using System.Text;
using Application.Abstractions.Messaging;

namespace Application.Industry.Blueprints.Get;

public sealed record GetBlueprintsQuery() : IQuery<List<BlueprintResponse>>;
