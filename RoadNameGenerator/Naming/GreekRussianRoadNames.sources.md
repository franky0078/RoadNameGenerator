# Greek and Russian road names

The two styles each contain 850 distinct entries per game category. A category describes how the name is used in Cities: Skylines II. It does not establish the legal classification of an actual road.

| Game category | Greek | Russian |
| --- | --- | --- |
| Dirt | Named unpaved roads and rural directions to real settlements. | Unpaved-road labels with actual settlement names in the accusative where required. |
| Alley | Side lanes marked Πάροδος, plus names from pedestrian and traffic-calmed streets. | Named переулки, проезды and тупики. |
| Residential | Names from residential and traffic-calmed streets. | Named улицы and a few well-known exceptions such as Арбат. |
| Standard | Names from secondary and tertiary roads. | Names from шоссе and тракты, plus major street names where needed. |
| Avenue | Named avenues and names from primary and secondary roads. Bare genitives such as Πατησίων are kept where used locally. | Named проспекты, бульвары and набережные. |
| Highway | 20 real route references, 8 real names, and 822 in-game connections between real places. | 52 real route references, 7 real names, and 791 in-game connections between real places. |

The fictional highways use nearby settlements. Greek pairs stay on the same landmass and their straight-line connection is checked against a coastline polygon. Russian pairs are selected in a geographically plausible distance range. Settlement pairs do not imply that the corresponding motorway exists.

Names were normalized to Unicode NFC. The selection removes broken labels, unnamed placeholders, road annotations, script conflicts, and duplicates after case, accent and punctuation normalization. Selected names were spot-checked for spelling and category. No runtime data download is required.

## Data sources and attribution

- **© OpenStreetMap contributors**, data available under the [Open Database License 1.0](https://opendatacommons.org/licenses/odbl/1-0/). See [OpenStreetMap copyright and license](https://www.openstreetmap.org/copyright). Source extracts from [OpenStreetData](https://openstreetdata.org/) include [Greek street names](https://files.openstreetdata.org/addresses/GR-streets.tsv.gz), [Russian street names](https://files.openstreetdata.org/addresses/RU-streets.tsv.gz), and the [Greek road network](https://files.openstreetdata.org/extracts/GR.osm.pbf). The adapted OpenStreetMap street-name data in the two C# name lists is made available under the ODbL. The source arrays in this directory contain the distributed selections.
- **GeoNames**, [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/). The [country extracts](https://download.geonames.org/export/dump/) and [Greek and Russian alternate names](https://download.geonames.org/export/dump/alternatenames/) supplied settlement names. Selection, local spellings, inflection, and pairing were adapted for in-game labels.
- **Natural Earth**, [public domain](https://www.naturalearthdata.com/about/terms-of-use/). The [1:10m Admin 0 polygons](https://www.naturalearthdata.com/downloads/10m-cultural-vectors/10m-admin-0-countries/) were used to filter coordinates and geographically screen proposed connections.
- Real route references and featured names were checked against regional reference lists, including the [Greek motorway classification map](https://www.capital.gr/Content/RelatedFiles/05/05e293ed94fb40009c526246859e973d.pdf), the [Russian federal road list](https://www.consultant.ru/document/cons_doc_LAW_107089/e45c1ada525c0422217ffeb3dc136fa1605526f0/), and [Avtodor](https://avtodor-tr.ru/road/).

The generator code is covered by the project license.
