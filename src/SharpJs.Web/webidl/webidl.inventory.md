# WebIDL Inventory

- Generated: `2026-12-31T01:19:21.5380000+00:00`
- Files: `350`
- Declarations: `3730`
- Event targets: `157`

## Sources

- Parser: `webidl2@24.5.0`
- WebRef IDL: `@webref/idl@3.88.3`
- WebRef CSS: `@webref/css@8.8.4`
- WebRef Events: `@webref/events@1.30.1`
- WebRef XRef: `@webref/xref@1.2.32`

## Declaration Kinds

- `callback`: `76`
- `callback interface`: `3`
- `dictionary`: `1136`
- `enum`: `404`
- `includes`: `273`
- `interface`: `1541`
- `interface mixin`: `129`
- `namespace`: `19`
- `typedef`: `149`

## Next Step

This inventory is the stable interchange format between the NodeApi collection layer and the C# binding emitter.
The preview emitter writes typedef, enum, callback, callback interface, dictionary, interface, and namespace bindings under `webidl/`.
When WebRef XRef can match a declaration, member, or argument to a specification definition, the inventory also carries the source anchor, heading, source-authored prose, and available specification usage expressions for XML documentation emission.
