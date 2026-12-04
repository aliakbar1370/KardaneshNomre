package ir.kardanesh.gradecalculator

import android.app.Activity
import android.os.Bundle
import android.graphics.Color
import android.graphics.Typeface
import android.graphics.drawable.GradientDrawable
import android.view.Gravity
import android.view.View
import android.view.WindowManager
import android.view.inputmethod.InputMethodManager
import android.content.Context
import android.text.InputType
import android.widget.Button
import android.widget.EditText
import android.widget.LinearLayout
import android.widget.ImageView
import android.widget.ScrollView
import android.widget.TextView
import java.util.Locale

class MainActivity : Activity() {
    private lateinit var writtenInput: EditText
    private lateinit var practicalInput: EditText
    private lateinit var resultText: TextView

    private val navy = Color.rgb(18, 54, 105)
    private val blue = Color.rgb(15, 105, 220)
    private val pale = Color.rgb(226, 241, 255)

    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)
        window.statusBarColor = Color.rgb(8, 76, 174)
        window.navigationBarColor = Color.rgb(8, 76, 174)
        window.setSoftInputMode(WindowManager.LayoutParams.SOFT_INPUT_ADJUST_RESIZE or WindowManager.LayoutParams.SOFT_INPUT_STATE_ALWAYS_HIDDEN)
        window.decorView.layoutDirection = View.LAYOUT_DIRECTION_RTL
        setContentView(createScreen())
    }

    private fun createScreen(): View {
        val page = ScrollView(this).apply {
            setBackground(GradientDrawable(GradientDrawable.Orientation.TOP_BOTTOM,
                intArrayOf(Color.rgb(211, 232, 255), Color.rgb(250, 253, 255), Color.rgb(211, 232, 255))).apply {
                cornerRadius = 0f
            })
            isFillViewport = true
            clipToPadding = false
            setPadding(0, 0, 0, dp(12))
            isVerticalScrollBarEnabled = false
        }
        val content = LinearLayout(this).apply {
            orientation = LinearLayout.VERTICAL
            gravity = Gravity.TOP or Gravity.CENTER_HORIZONTAL
            setPadding(dp(20), dp(10), dp(20), dp(22))
            layoutDirection = View.LAYOUT_DIRECTION_RTL
        }
        content.addView(ImageView(this).apply {
            setImageResource(R.drawable.ic_header_emblem)
            scaleType = ImageView.ScaleType.FIT_CENTER
            contentDescription = "کلاه فارغ‌التحصیلی، جام و شاخه‌های گندم"
        }, LinearLayout.LayoutParams(dp(160), dp(104)).apply {
            gravity = Gravity.CENTER_HORIZONTAL
            bottomMargin = dp(4)
        })
        content.addView(TextView(this).apply {
            text = "محاسبه نمرات"
            textSize = 28f
            setTextColor(Color.rgb(13, 50, 110))
            typeface = Typeface.DEFAULT_BOLD
            gravity = Gravity.CENTER
        }, centeredParams(bottom = 1))
        content.addView(TextView(this).apply {
            text = "سامانه محاسبه نمرات هنرستان"
            textSize = 14f
            setTextColor(Color.rgb(20, 91, 178))
            gravity = Gravity.CENTER
        }, centeredParams(bottom = 14))

        val fieldsCard = LinearLayout(this).apply {
            orientation = LinearLayout.VERTICAL
            gravity = Gravity.CENTER
            setPadding(dp(16), dp(16), dp(16), dp(16))
            background = rounded(Color.WHITE, Color.rgb(184, 216, 250), 26, 2)
            elevation = dp(8).toFloat()
        }
        fieldsCard.addView(TextView(this).apply {
            text = "ورود نمرات"
            textSize = 18f
            setTextColor(navy)
            typeface = Typeface.DEFAULT_BOLD
            gravity = Gravity.CENTER
            setPadding(0, 0, 0, dp(14))
        }, LinearLayout.LayoutParams(LinearLayout.LayoutParams.MATCH_PARENT, LinearLayout.LayoutParams.WRAP_CONTENT))
        fieldsCard.addView(inputRow("نمره کتبی", "مثلاً ۷۵").also { writtenInput = it.second }.first,
            LinearLayout.LayoutParams(LinearLayout.LayoutParams.MATCH_PARENT, LinearLayout.LayoutParams.WRAP_CONTENT).apply { bottomMargin = dp(12) })
        fieldsCard.addView(inputRow("نمره عملی", "مثلاً ۸۵").also { practicalInput = it.second }.first,
            LinearLayout.LayoutParams(LinearLayout.LayoutParams.MATCH_PARENT, LinearLayout.LayoutParams.WRAP_CONTENT))
        content.addView(fieldsCard, centeredParams(bottom = 16))

        content.addView(Button(this).apply {
            text = "محاسبه نمره"
            textSize = 19f
            isAllCaps = false
            typeface = Typeface.DEFAULT_BOLD
            setTextColor(Color.WHITE)
            background = GradientDrawable(GradientDrawable.Orientation.LEFT_RIGHT,
                intArrayOf(Color.rgb(0, 125, 255), Color.rgb(0, 65, 180))).apply {
                cornerRadius = dp(32).toFloat()
                setStroke(dp(2), Color.rgb(150, 210, 255))
            }
            elevation = dp(7).toFloat()
            setOnClickListener { calculateGrade() }
        }, LinearLayout.LayoutParams(dp(270), dp(58)).apply {
            gravity = Gravity.CENTER_HORIZONTAL
            bottomMargin = dp(16)
        })

        resultText = TextView(this).apply {
            text = "🏆  نمره نهایی شما:\n--"
            textSize = 19f
            setTextColor(navy)
            typeface = Typeface.DEFAULT_BOLD
            gravity = Gravity.CENTER
            setPadding(dp(14), dp(18), dp(14), dp(18))
            background = rounded(Color.rgb(255, 252, 240), Color.rgb(244, 190, 65), 24, 2)
            elevation = dp(5).toFloat()
        }
        content.addView(resultText, centeredParams(bottom = 20))
        content.addView(TextView(this).apply {
            text = "طراحی و توسعه: علی‌اکبر احمدی"
            textSize = 12f
            setTextColor(navy)
            gravity = Gravity.CENTER
            setPadding(0, dp(8), 0, dp(4))
        }, centeredParams())
        page.addView(content)
        return page
    }

    private fun inputRow(title: String, hintText: String): Pair<LinearLayout, EditText> {
        val row = LinearLayout(this).apply {
            orientation = LinearLayout.HORIZONTAL
            gravity = Gravity.CENTER_VERTICAL
            layoutDirection = View.LAYOUT_DIRECTION_RTL
        }
        row.addView(TextView(this).apply {
            text = title
            textSize = 16f
            setTextColor(navy)
            typeface = Typeface.DEFAULT_BOLD
            gravity = Gravity.CENTER
        }, LinearLayout.LayoutParams(dp(104), dp(54)))
        val field = gradeField(hintText)
        row.addView(field, LinearLayout.LayoutParams(0, dp(54), 1f))
        return Pair(row, field)
    }

    private fun gradeField(hintText: String) = EditText(this).apply {
        hint = hintText
        textSize = 17f
        gravity = Gravity.CENTER
        textAlignment = View.TEXT_ALIGNMENT_CENTER
        inputType = InputType.TYPE_CLASS_NUMBER or InputType.TYPE_NUMBER_FLAG_DECIMAL
        setSingleLine(true)
        setPadding(dp(8), dp(6), dp(8), dp(6))
        layoutDirection = View.LAYOUT_DIRECTION_LTR
        background = rounded(Color.rgb(248, 251, 255), Color.rgb(76, 145, 220), 16, 2)
        setSelectAllOnFocus(true)
    }

    private fun rounded(fill: Int, stroke: Int, radius: Int, strokeWidth: Int) =
        GradientDrawable().apply {
            setColor(fill)
            cornerRadius = dp(radius).toFloat()
            setStroke(dp(strokeWidth), stroke)
        }

    private fun calculateGrade() {
        val written = parseGrade(writtenInput.text.toString())
        val practical = parseGrade(practicalInput.text.toString())
        if (written == null || practical == null || written !in 0.0..100.0 || practical !in 0.0..100.0) {
            resultText.text = "لطفاً هر دو نمره را بین ۰ تا ۱۰۰ وارد کنید."
            resultText.setTextColor(Color.rgb(180, 55, 45))
            return
        }
        val finalGrade = (written * 0.25 + practical * 0.75) / 5.0
        val passed = finalGrade >= 14.0 && written >= 50.0 && practical >= 70.0
        resultText.text = if (passed) {
            "🏆  نمره نهایی: ${String.format(Locale.US, "%.2f", finalGrade)}\nوضعیت: قبول"
        } else {
            "کد مردودی: ۹۲"
        }
        resultText.setTextColor(if (passed) Color.rgb(30, 125, 75) else Color.rgb(180, 55, 45))
        writtenInput.text.clear()
        practicalInput.text.clear()
        val manager = getSystemService(Context.INPUT_METHOD_SERVICE) as InputMethodManager
        manager.hideSoftInputFromWindow(practicalInput.windowToken, 0)
        writtenInput.clearFocus()
        practicalInput.clearFocus()
    }

    private fun parseGrade(raw: String): Double? {
        val normalized = raw.trim()
            .replace('۰', '0').replace('۱', '1').replace('۲', '2')
            .replace('۳', '3').replace('۴', '4').replace('۵', '5')
            .replace('۶', '6').replace('۷', '7').replace('۸', '8').replace('۹', '9')
            .replace('٠', '0').replace('١', '1').replace('٢', '2')
            .replace('٣', '3').replace('٤', '4').replace('٥', '5')
            .replace('٦', '6').replace('٧', '7').replace('٨', '8').replace('٩', '9')
            .replace(',', '.')
        return normalized.toDoubleOrNull()
    }

    private fun centeredParams(bottom: Int = 0) = LinearLayout.LayoutParams(
        LinearLayout.LayoutParams.MATCH_PARENT, LinearLayout.LayoutParams.WRAP_CONTENT
    ).apply { bottomMargin = dp(bottom) }

    private fun dp(value: Int): Int = (value * resources.displayMetrics.density).toInt()
}