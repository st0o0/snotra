---
uid: streams-basics
title: Basics and working with Flows
---

# Basics and Working with Flows

## Core Concepts

Akka Streams is a library to process and transfer a sequence of elements using bounded buffer space.
This latter property is what we refer to as *boundedness* and it is the defining feature of Akka Streams.
Translated to everyday terms it is possible to express a chain (or as we see later, graphs)

[!code-csharp[Main](../../../src/core/Akka.Docs.Tests/Streams/BasicsSpec.cs?name=Source "Stream source")]

See <xref:Akka.Actor.IActorRef> and <xref:Akka.Streams.Dsl.Source`1?displayProperty=nameWithType>.
