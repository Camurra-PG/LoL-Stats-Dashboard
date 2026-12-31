interface StatCardProps {
    label: string
    value: string | number
    sub: string
}

function StatCard({ label, value, sub }: StatCardProps) {
    return (
        <div className="stat-card">
            <p className="stat-label">{label}</p>
            <p className="stat-value">{value}</p>
            <p className="stat-sub">{sub}</p>
        </div>
    )
}

export default StatCard