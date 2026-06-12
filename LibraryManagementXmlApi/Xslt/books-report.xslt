<?xml version="1.0" encoding="UTF-8"?>
<xsl:stylesheet version="1.0"
  xmlns:xsl="http://www.w3.org/1999/XSL/Transform">

  <xsl:output method="html" indent="yes" encoding="UTF-8"/>

  <xsl:template match="/">
    <html>
      <head>
        <title>Library Books Report</title>
        <style>
          body { font-family: Arial, sans-serif; margin: 24px; }
          h1 { color: #1f3c88; }
          table { border-collapse: collapse; width: 100%; margin-top: 16px; }
          th, td { border: 1px solid #ccc; padding: 8px; text-align: left; }
          th { background-color: #1f3c88; color: #fff; }
          tr:nth-child(even) { background-color: #f5f7fb; }
        </style>
      </head>
      <body>
        <h1>Library Books Report</h1>
        <p>Generated from books.xml using XSLT transformation.</p>
        <table>
          <thead>
            <tr>
              <th>Title</th>
              <th>Author</th>
              <th>Year</th>
              <th>Category</th>
            </tr>
          </thead>
          <tbody>
            <xsl:for-each select="//Book">
              <tr>
                <td><xsl:value-of select="Title"/></td>
                <td><xsl:value-of select="Author"/></td>
                <td><xsl:value-of select="Year"/></td>
                <td><xsl:value-of select="Category"/></td>
              </tr>
            </xsl:for-each>
          </tbody>
        </table>
      </body>
    </html>
  </xsl:template>

</xsl:stylesheet>
