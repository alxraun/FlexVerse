# Third-party notices

FlexVerse is released under the [MIT License](LICENSE). The following notices
cover third-party components included in FlexVerse and dependencies supplied
separately by players, mod developers, and contributors.

## Components distributed with FlexVerse

| Component | Where it ships | License |
| --- | --- | --- |
| [Flexbox](#flexbox) | Compiled into `FlexVerse.dll` in the RimWorld mod and NuGet package | BSD 3-Clause |
| [Mono.Cecil](#monocecil) | Bundled with the MSBuild task in the NuGet package | MIT |

### Flexbox

FlexVerse includes an [adapted copy](Source/FlexVerse/Flexbox/) of
[ru-ace/Flexbox](https://github.com/ru-ace/Flexbox), a C# port of Facebook’s
Yoga layout engine derived from LoveYoga by endlesstravel.

**BSD 3-Clause license**

```text
BSD License

For yoga software

Copyright (c) 2014-present, Facebook, Inc. All rights reserved.
Copyright (c) 2017-present, Krzysztof Kowalczyk. All rights reserved.
Copyright (c) 2019, endlesstravel (https://github.com/endlesstravel)
Copyright (c) 2019, ace (https://github.com/ru-ace)


Redistribution and use in source and binary forms, with or without modification,
are permitted provided that the following conditions are met:

 * Redistributions of source code must retain the above copyright notice, this
   list of conditions and the following disclaimer.

 * Redistributions in binary form must reproduce the above copyright notice,
   this list of conditions and the following disclaimer in the documentation
   and/or other materials provided with the distribution.

 * Neither the name Facebook nor the names of its contributors may be used to
   endorse or promote products derived from this software without specific
   prior written permission.

THIS SOFTWARE IS PROVIDED BY THE COPYRIGHT HOLDERS AND CONTRIBUTORS "AS IS" AND
ANY EXPRESS OR IMPLIED WARRANTIES, INCLUDING, BUT NOT LIMITED TO, THE IMPLIED
WARRANTIES OF MERCHANTABILITY AND FITNESS FOR A PARTICULAR PURPOSE ARE
DISCLAIMED. IN NO EVENT SHALL THE COPYRIGHT HOLDER OR CONTRIBUTORS BE LIABLE FOR
ANY DIRECT, INDIRECT, INCIDENTAL, SPECIAL, EXEMPLARY, OR CONSEQUENTIAL DAMAGES
(INCLUDING, BUT NOT LIMITED TO, PROCUREMENT OF SUBSTITUTE GOODS OR SERVICES;
LOSS OF USE, DATA, OR PROFITS; OR BUSINESS INTERRUPTION) HOWEVER CAUSED AND ON
ANY THEORY OF LIABILITY, WHETHER IN CONTRACT, STRICT LIABILITY, OR TORT
(INCLUDING NEGLIGENCE OR OTHERWISE) ARISING IN ANY WAY OUT OF THE USE OF THIS
SOFTWARE, EVEN IF ADVISED OF THE POSSIBILITY OF SUCH DAMAGE.
```

### Mono.Cecil

The FlexVerse MSBuild task uses [Mono.Cecil 0.11.6](https://www.nuget.org/packages/Mono.Cecil/0.11.6)
to rewrite property accessors after compilation. The NuGet package includes
four assemblies under `tasks/` for use at build time only.

- `Mono.Cecil.dll`
- `Mono.Cecil.Mdb.dll`
- `Mono.Cecil.Pdb.dll`
- `Mono.Cecil.Rocks.dll`

**[MIT license](https://github.com/jbevain/cecil/blob/0.11.6/LICENSE.txt)**

```text
Copyright (c) 2008 - 2015 Jb Evain
Copyright (c) 2008 - 2011 Novell, Inc.

Permission is hereby granted, free of charge, to any person obtaining
a copy of this software and associated documentation files (the
"Software"), to deal in the Software without restriction, including
without limitation the rights to use, copy, modify, merge, publish,
distribute, sublicense, and/or sell copies of the Software, and to
permit persons to whom the Software is furnished to do so, subject to
the following conditions:

The above copyright notice and this permission notice shall be
included in all copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND,
EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF
MERCHANTABILITY, FITNESS FOR A PARTICULAR PURPOSE AND
NONINFRINGEMENT. IN NO EVENT SHALL THE AUTHORS OR COPYRIGHT HOLDERS BE
LIABLE FOR ANY CLAIM, DAMAGES OR OTHER LIABILITY, WHETHER IN AN ACTION
OF CONTRACT, TORT OR OTHERWISE, ARISING FROM, OUT OF OR IN CONNECTION
WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE SOFTWARE.
```

## Separately supplied dependencies

### Game and runtime

- **RimWorld** by Ludeon Studios provides the game environment. Players and
  contributors running live tests supply their own copy.
- **[Harmony](https://github.com/pardeike/Harmony)** by Andreas Pardeike
  is installed as a separate mod (`brrainz.harmony`) under the MIT License.

### Build and reference packages

| NuGet package | Version | Purpose | License or terms |
| --- | --- | --- | --- |
| [Krafs.Rimworld.Ref](https://www.nuget.org/packages/Krafs.Rimworld.Ref/1.7.5041) | 1.7.5041 | RimWorld API references | [Ludeon Studios, reference use only](https://www.nuget.org/packages/Krafs.Rimworld.Ref/1.7.5041/License) |
| [Lib.Harmony.Ref](https://www.nuget.org/packages/Lib.Harmony.Ref) | `*-*` (floating) | Harmony API references | MIT |
| [Microsoft.Build.Framework](https://www.nuget.org/packages/Microsoft.Build.Framework/17.12.6) | 17.12.6 | Task interfaces supplied by MSBuild | MIT |
| [Microsoft.CodeAnalysis.CSharp](https://www.nuget.org/packages/Microsoft.CodeAnalysis.CSharp/4.8.0) | 4.8.0 | Roslyn source generation and compiler tests | MIT |
| [CSharpier.MSBuild](https://www.nuget.org/packages/CSharpier.MSBuild/1.3.0) | 1.3.0 | Source formatting | MIT |

### Test tools

| Tool | Purpose | License |
| --- | --- | --- |
| [xunit 2.9.2](https://www.nuget.org/packages/xunit/2.9.2) | Offline test framework | Apache-2.0 |
| [xunit.runner.visualstudio 2.8.2](https://www.nuget.org/packages/xunit.runner.visualstudio/2.8.2) | Test discovery and execution | Apache-2.0 |
| [Microsoft.NET.Test.Sdk 17.12.0](https://www.nuget.org/packages/Microsoft.NET.Test.Sdk/17.12.0) | .NET test host integration | MIT |

RimWorldHarness (`rwh`) launches RimWorld and runs live scenarios using
[`rwh.yaml`](rwh.yaml). The live test runner uses `uv` to provision pytest
and PyYAML.
