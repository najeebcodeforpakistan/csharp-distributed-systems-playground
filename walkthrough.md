# C# Distributed Systems Playground

## The broker delivered version 2 first

The first message adds 40 cents. Applying it immediately would advance the cursor past the missing credit. Instead, the consumer returns Gap and leaves the balance untouched. The driver supplies the missing message, repeats it and then delivers version 2 again.

```text
v2: Gap, balance 0
v1: Applied, balance 100
v1: Duplicate, balance 100
v2: Applied, balance 140
```

A duplicate with a different amount is a conflict. Investigate the producer before acknowledging it. Versions belong to accounts, so another account may use version 1 independently. Checked arithmetic runs before the history changes. The overflow test demonstrates why that ordering matters.

## Take it beyond the simulation

The lock protects one process. Restarting loses all state, the history grows without limit and a gap requires explicit redelivery. In a durable consumer, store the inbox and balance in one database transaction with a unique account/version key. Acknowledge only after commit. Set a bounded retry policy for gaps and route unresolved ones for investigation.

Try adding a second consumer and killing one after commit but before acknowledgement. Verify the stored balance after replay. That experiment requires durable storage beyond this lab.
