---
url: /api/Terp.Hosting.SetupChain1.md
---
# SetupChain

**Namespace:** [`Terp.Hosting`](./Terp.Hosting.Namespace)\
**Full name:** `Terp.Hosting.SetupChain\`1\`

A fluent chain that applies [`ISetup`](./Terp.Hosting.ISetup) instances to a target while preserving the concrete target type. Each [`SetupChain.Add`](./Terp.Hosting.SetupChain1) or [`SetupChain.Add`](./Terp.Hosting.SetupChain1) call applies the setup immediately; there is no deferred execution. Obtain a chain with [`BuilderSetupChainExtensions.Setups`](./Terp.Hosting.BuilderSetupChainExtensions) (builder) or [`ApplicationSetupChainExtensions.Setups`](./Terp.Hosting.ApplicationSetupChainExtensions) (application).

## Type parameters

* `TTarget`: The concrete target type, inferred from the receiver and preserved across the chain.

## Methods

### `Add`

```csharp
Add()
```

Creates a `TSetup` with its parameterless constructor and applies it to the target immediately.

#### Type parameters

* `TSetup`: The setup type.

#### Returns

This chain, for further chaining.

#### Exceptions

* `InvalidOperationException`: The setup matches no supported target.

### `Add`

```csharp
Add(ISetup setup)
```

Applies the given `setup` to the target immediately.

#### Parameters

* `setup`: The setup to apply.

#### Returns

This chain, for further chaining.

#### Exceptions

* `ArgumentNullException`: `setup` is `null`.
* `InvalidOperationException`: The setup matches no supported target.
